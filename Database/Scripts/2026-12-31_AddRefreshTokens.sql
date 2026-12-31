/*
    JWT refresh tokens for the portal login.

    Adds the RefreshTokens table and the three stored procedures the API uses:
      - dbo.RefreshTokensCreate  : saves a new refresh token after a successful login
      - dbo.RefreshTokensRotate  : swaps a valid refresh token for a new one (the old one stops working)
      - dbo.RefreshTokensRevoke  : ends a refresh token on logout

    Only the SHA-256 hash of a token is stored, never the token itself.
    Safe to run more than once.
*/

IF OBJECT_ID(N'dbo.RefreshTokens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RefreshTokens
    (
        Id            INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_RefreshTokens PRIMARY KEY,
        UserId        INT                NOT NULL CONSTRAINT FK_RefreshTokens_Users
                                                  REFERENCES dbo.Users (Id) ON DELETE CASCADE,
        TokenHash     NVARCHAR(64)       NOT NULL,
        ExpiresAtUtc  DATETIME2          NOT NULL,
        CreatedAtUtc  DATETIME2          NOT NULL CONSTRAINT DF_RefreshTokens_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
        RevokedAtUtc  DATETIME2          NULL
    );

    CREATE UNIQUE INDEX UX_RefreshTokens_TokenHash ON dbo.RefreshTokens (TokenHash);
    CREATE INDEX IX_RefreshTokens_UserId ON dbo.RefreshTokens (UserId);
END
GO

CREATE OR ALTER PROCEDURE dbo.RefreshTokensCreate
    @UserId       INT,
    @TokenHash    NVARCHAR(64),
    @ExpiresAtUtc DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    -- Housekeeping: drop this user's tokens that can no longer be used.
    DELETE FROM dbo.RefreshTokens
    WHERE UserId = @UserId
      AND (RevokedAtUtc IS NOT NULL OR ExpiresAtUtc <= SYSUTCDATETIME());

    INSERT INTO dbo.RefreshTokens (UserId, TokenHash, ExpiresAtUtc)
    VALUES (@UserId, @TokenHash, @ExpiresAtUtc);
END
GO

/*
    Returns the user (Id, Email, FirstName, LastName) when @OldTokenHash is valid, and nothing otherwise.
    A valid token: not revoked, not expired, and its user can still log in to the portal (is an admin).
*/
CREATE OR ALTER PROCEDURE dbo.RefreshTokensRotate
    @OldTokenHash    NVARCHAR(64),
    @NewTokenHash    NVARCHAR(64),
    @NewExpiresAtUtc DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @UserId INT = NULL;

    BEGIN TRANSACTION;

    UPDATE r
    SET    r.RevokedAtUtc = SYSUTCDATETIME(),
           @UserId = r.UserId
    FROM   dbo.RefreshTokens r WITH (UPDLOCK, ROWLOCK)
    WHERE  r.TokenHash = @OldTokenHash
      AND  r.RevokedAtUtc IS NULL
      AND  r.ExpiresAtUtc > SYSUTCDATETIME()
      AND  EXISTS (SELECT 1 FROM dbo.Admins a WHERE a.AdminId = r.UserId);

    IF @UserId IS NOT NULL
        INSERT INTO dbo.RefreshTokens (UserId, TokenHash, ExpiresAtUtc)
        VALUES (@UserId, @NewTokenHash, @NewExpiresAtUtc);

    COMMIT TRANSACTION;

    SELECT u.Id, u.Email, u.FirstName, u.LastName
    FROM   dbo.Users u
    WHERE  u.Id = @UserId;
END
GO

CREATE OR ALTER PROCEDURE dbo.RefreshTokensRevoke
    @TokenHash NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RefreshTokens
    SET    RevokedAtUtc = SYSUTCDATETIME()
    WHERE  TokenHash = @TokenHash
      AND  RevokedAtUtc IS NULL;
END
GO
