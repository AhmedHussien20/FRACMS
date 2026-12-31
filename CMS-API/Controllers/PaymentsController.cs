using Application_Layer.DTOs;
using Application_Layer.DTOs.IzbDTOs;
using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Domain_Layer.Models;
using Infrustructure_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    public class PaymentsController : BaseController
    {
        private readonly IDataService _db;
        private readonly IZanacoService _zanacoService;
        private readonly IPaymentService _paymentService;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
        private readonly IConfiguration _config;
        public PaymentsController(IDataService db, IZanacoService zanacoService, IConfiguration config, IPaymentService paymentService)
        {
            _db = db;
            _zanacoService = zanacoService;
            _config = config;
            _paymentService = paymentService;
        }

        //create
        [HttpPost]
        [Route("kycValidate")]
        [AllowAnonymous]

        public async Task<ActionResult<ResponseModelKyc>> farmerKyc([FromBody] KYCRequestModel models)
        {
            Microsoft.AspNetCore.Http.IHeaderDictionary headers = HttpContext.Request.Headers;
            try
            {
                var auth = await _db.GetAuthorization();
                if (auth != null)
                {
                    var output = await _db.FarmerKyc(auth.Token, models.Results);
                    if (output.Status == 700)
                    {
                        var ad = await authDevice();
                        if (ad.Value.Status == 0)
                        {
                            auth = await _db.GetAuthorization();
                            output = await _db.FarmerKyc(auth.Token, models.Results);
                        }
                    }
                    return _response.getResponse(output, "Authentication Failed"); // Returning the dummy device authentication model
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Failed to get authorization"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        //create
        [HttpPost]
        [Route("authDevices")]
        [AllowAnonymous]

        public async Task<ActionResult<DevicesAuthModel>> authDevice()
        {
            try
            {
                var auth = await _db.GetAuthorization();
                if (auth != null)
                {
                    string username = auth.Username; // Assuming "username" is the header key for username
                    string password = auth.Password; // Assuming "password" is the header key for password

                    // For demonstration purposes, creating a dummy DevicesAuthModel
                    var output = await _db.DevicesAuthentication(username, password);
                    return _response.getResponse(output, "Authentication Failed"); // Returning the dummy device authentication model

                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Failed to get authorization"
                    };
                    return Ok(response);
                }

            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //create
        [HttpGet]
        [Route("getPaymentProviderInformation")]
        [AllowAnonymous]

        public async Task<ActionResult<PaymentProviderModel>> getPaymentProviderInformation()
        {
            Microsoft.AspNetCore.Http.IHeaderDictionary headers = HttpContext.Request.Headers;
            try
            {
                var auth = await _db.GetAuthorization();
                if (auth != null)
                {
                    string username = auth.Username; // Assuming "username" is the header key for username
                    string password = auth.Password; // Assuming "password" is the header key for password
                    string token = auth.Token; // Assuming "password" is the header key for password

                    // Validate username and password, perform authentication logic

                    // Example validation: Check if username and password are not empty
                    if (string.IsNullOrEmpty(token))
                    {
                        return BadRequest("Token Invalid");
                    }

                    // You can continue with your authentication logic here using username and password

                    // For demonstration purposes, creating a dummy DevicesAuthModel
                    var output = await _db.GetPaymentProviders(token);

                    if (output.Success)
                    {
                        try
                        {
                            foreach (var modelData in output.Data)
                            {
                                try
                                {

                                    int data = await _db.PaymentProviderCreate(modelData);


                                    if (modelData.Branches != null)
                                    {
                                        foreach (var branch in modelData.Branches)
                                        {
                                            data = await _db.BranchCreate(branch, modelData.Id);
                                        }
                                    }

                                    jsonResponseArray.Add(new ResponseModel
                                    {
                                        error = false,
                                        results = data
                                    });

                                }
                                catch (Exception e)
                                {
                                    jsonResponseArray.Add(new ResponseModel
                                    {
                                        error = true,
                                        errorMessage = e.Message
                                    });
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            return _response.errorResponse(e.Message);
                        }
                    }

                    return _response.getResponse(jsonResponseArray, ""); // Returning the dummy device authentication model
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Failed to get authorization"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("GetPaymentProviders")]
        [AllowAnonymous]

        public async Task<ActionResult<DataModelPay>> GetPaymentProvider(int page = 1, int rowCount = 750)
        {
            try
            {
                var output = await _db.GetPaymentProviderApp(page, rowCount);
                if (output != null)
                {
                    DynamicResponse response = new DynamicResponse
                    {
                        error = false,
                        TotalRows = 1,
                        TotalPage = 1,
                        results = output
                    };
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Payment Provider does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //[HttpGet]
        //[Route("GetPaymentProviders")]
        //public ActionResult GetPaymentProvider(int page = 1, int rowCount = 750)
        //{
        //    try
        //    {
        //        var output = new List<DataModelPay>
        //{
        //    new DataModelPay{ Branches=null, Uid=68, Id=34, Name="Bayport Financial Services", Type="BANK", uuid="000227"},
        //    new DataModelPay{ Branches=null, Uid=66, Id=33, Name="Ecobank", Type="BANK", uuid="000213"},
        //    new DataModelPay{ Branches=null, Uid=64, Id=32, Name="Access Bank", Type="BANK", uuid="000217"},
        //    new DataModelPay{ Branches=null, Uid=63, Id=31, Name="First Alliance Bank", Type="BANK", uuid="000218"},
        //    new DataModelPay{ Branches=null, Uid=62, Id=30, Name="First Capital Bank", Type="BANK", uuid="000030"},
        //    new DataModelPay{ Branches=null, Uid=61, Id=29, Name="BancABC", Type="BANK", uuid="000253"},
        //    new DataModelPay{ Branches=null, Uid=60, Id=28, Name="The United Bank of Zambia", Type="BANK", uuid="000028"},
        //    new DataModelPay{ Branches=null, Uid=55, Id=24, Name="Standard Chartered Bank", Type="BANK", uuid="000215"},
        //    new DataModelPay{ Branches=null, Uid=54, Id=23, Name="Stanbic Bank Zambia", Type="BANK", uuid="000004"},
        //    new DataModelPay{ Branches=null, Uid=53, Id=22, Name="Citibank Zambia", Type="BANK", uuid="000003"},
        //    new DataModelPay{ Branches=null, Uid=52, Id=21, Name="Absa Bank Zambia PLC", Type="BANK", uuid="000219"},
        //    new DataModelPay{ Branches=null, Uid=51, Id=20, Name="Bank of Zambia", Type="BANK", uuid="000020"},
        //    new DataModelPay{ Branches=null, Uid=50, Id=19, Name="AIRTEL", Type="MNO (Mobile Money)", uuid="000202"},
        //    new DataModelPay{ Branches=null, Uid=49, Id=18, Name="MTN", Type="MNO (Mobile Money)", uuid="000203"},
        //    new DataModelPay{ Branches=null, Uid=48, Id=17, Name="ZAMTEL", Type="MNO (Mobile Money)", uuid="000201"},
        //    new DataModelPay{ Branches=null, Uid=47, Id=16, Name="Zambia National Commercial Bank", Type="BANK", uuid="000001"},
        //    new DataModelPay{ Branches=null, Uid=46, Id=15, Name="Bank of China", Type="BANK", uuid="000208"},
        //    new DataModelPay{ Branches=null, Uid=45, Id=14, Name="United Bank for Africa", Type="BANK", uuid="000216"},
        //    new DataModelPay{ Branches=null, Uid=44, Id=13, Name="AB Bank", Type="BANK", uuid="000212"},
        //    new DataModelPay{ Branches=null, Uid=43, Id=12, Name="Indo Zambia Bank", Type="BANK", uuid="000009"},
        //    new DataModelPay{ Branches=null, Uid=42, Id=11, Name="Atlasmara", Type="BANK", uuid="000235"},
        //    new DataModelPay{ Branches=null, Uid=41, Id=10, Name="Zambia Industrial Commercial Bank", Type="BANK", uuid="000214"},
        //    new DataModelPay{ Branches=null, Uid=40, Id=9, Name="First National Bank", Type="BANK", uuid="000211"},
        //    new DataModelPay{ Branches=null, Uid=59, Id=8, Name="Entrepreneurs Financial Centre", Type="BANK", uuid="000008"},
        //    new DataModelPay{ Branches=null, Uid=39, Id=7, Name="Zambia National Building Society", Type="BANK", uuid="000237"},
        //    new DataModelPay{ Branches=null, Uid=65, Id=6, Name="543/Cgrate", Type="WALLET", uuid="000207"},
        //    new DataModelPay{ Branches=null, Uid=38, Id=5, Name="MyPay", Type="WALLET", uuid="000226"},
        //    new DataModelPay{ Branches=null, Uid=37, Id=4, Name="Kazang", Type="WALLET", uuid="000206"},
        //    new DataModelPay{ Branches=null, Uid=36, Id=3, Name="Jabu", Type="WALLET", uuid="000238"},
        //    new DataModelPay{ Branches=null, Uid=35, Id=2, Name="BEVURA", Type="WALLET", uuid="000248"},
        //    new DataModelPay{ Branches=null, Uid=34, Id=1, Name="NATSAVE", Type="BANK", uuid="000225"}
        //};

        //        DynamicResponse response = new DynamicResponse
        //        {
        //            error = false,
        //            TotalRows = output.Count,
        //            TotalPage = 1,
        //            results = output
        //        };

        //        return Ok(response);
        //    }
        //    catch (Exception e)
        //    {
        //        return _response.errorResponse(e.Message);
        //    }
        //}

        [HttpGet]
        [Route("GetBranches")]
        [AllowAnonymous]

        public async Task<ActionResult<Branches>> GetBranch(int page = 1, int rowCount = 750)
        {
            try
            {
                var output = await _db.GetBranchesApp(page, rowCount);
                if (output != null)
                {
                    DynamicResponse response = new DynamicResponse
                    {
                        error = false,
                        TotalRows = 1,
                        TotalPage = 1,
                        results = output
                    };
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Branches does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //create
        [HttpPost]
        [Route("createTransactions")]
        [AllowAnonymous]

        public async Task<ActionResult<TransactionsModel>> createTransactions([FromBody] TransactionsRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var locationData = await _db.NetLocationGet(modelData.Location);
                        if (locationData != null)
                        {
                            var output = await _db.TransactionsCreate(modelData);
                            if (output > 0)
                            {
                                jsonResponseArray.Add(new ResponseModel
                                {
                                    error = false,
                                    results = output
                                });
                            }
                            else
                            {
                                jsonResponseArray.Add(new ResponseModel
                                {
                                    error = true,
                                    errorMessage = "Error while making purchase"
                                });
                            }
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Location not found"
                            });
                        }
                    }
                    catch (Exception e)
                    {
                        jsonResponseArray.Add(new ResponseModel
                        {
                            error = true,
                            errorMessage = e.Message
                        });
                    }
                }
                return _response.getResponse(jsonResponseArray, "");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getTransactions")]
        [AllowAnonymous]

        public async Task<ActionResult<TransactionsModel>> getTransactionsById(int id)
        {
            try
            {
                var output = await _db.TransactionsGet(id);
                return _response.getResponse(output, "Transactions not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpPost]
        [Route("getAllTransactions")]
        [AllowAnonymous]

        public async Task<ActionResult<IEnumerable<TransactionsModel>>> getAllTransactions([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.TransactionsGetAll(model);
                return _response.getResponse(output, "Transactions not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateTransactions")]
        [AllowAnonymous]

        public async Task<ActionResult<TransactionsModel>> updateTransactions([FromBody] TransactionsModel model)
        {
            try
            {
                await _db.TransactionsUpdate(model);
                return _response.getResponse("", "Transactions not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteTransactions")]
        [AllowAnonymous]

        public async Task<ActionResult<TransactionsModel>> deleteUserAsync(int id)
        {
            try
            {
                await _db.TransactionsDelete(id);
                return _response.getResponse("", "Transactions Cold not be deleted");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost("verify-customer")]
        [AllowAnonymous]

        public async Task<IActionResult> VerifyCustomer([FromBody] VerifyCustomerRequest request)
        {
            
        //    Encryption _encryption = new Encryption();

        //var password = "+hdCdZpGjSbghDPURXUsPltHiZA/aEhv7ep8nlqAHzU=";
        //    password = _encryption.Decrypt(request.AccountNumber);
        //    return Ok(password);
            if (string.IsNullOrWhiteSpace(request.AccountNumber) || string.IsNullOrWhiteSpace(request.InstId))
                return BadRequest("AccountNumber and InstId are required.");
            
            request.InstId = request.InstId.Trim();
            request.AccountNumber = request.AccountNumber.Trim();

            if(!request.InstId.All(char.IsDigit))
                return BadRequest("InstId must contain digists inly.");

            if (!request.AccountNumber.All(char.IsDigit))
                return BadRequest("AccountNumber must contain digists inly.");

            if(request.InstId.Length < 4 || request.InstId.Length > 20)
                return BadRequest("InstId must between 4 and 20 digits.");

            if (request.AccountNumber.Length < 5 || request.AccountNumber.Length > 30)
                return BadRequest("AccountNumber must between 5 and 30 digits.");
            VerifyAccountRequest verifyAccount = new VerifyAccountRequest();
            verifyAccount.account_number=request.AccountNumber;
            verifyAccount.institution_code=request.InstId;
            verifyAccount.account_holder_name = request.account_holder_name;

            var result = await _paymentService.VerifyAccountAsync(verifyAccount);

            //await _db.LogAsync("VerifyCustomer", request, result, result.RespCode, result.RespCode == "ZWS-00");

            return Ok(result);
        }

        [HttpPost("verify-customer2")]
        [AllowAnonymous]

        public async Task<IActionResult> VerifyCustomer2([FromBody] VerifyCustomerRequest request)
        {

            //    Encryption _encryption = new Encryption();

            //var password = "+hdCdZpGjSbghDPURXUsPltHiZA/aEhv7ep8nlqAHzU=";
            //    password = _encryption.Decrypt(request.AccountNumber);
            //    return Ok(password);
            if (string.IsNullOrWhiteSpace(request.AccountNumber) || string.IsNullOrWhiteSpace(request.InstId))
                return BadRequest("AccountNumber and InstId are required.");

            request.InstId = request.InstId.Trim();
            request.AccountNumber = request.AccountNumber.Trim();

            if (!request.InstId.All(char.IsDigit))
                return BadRequest("InstId must contain digists inly.");

            if (!request.AccountNumber.All(char.IsDigit))
                return BadRequest("AccountNumber must contain digists inly.");

            if (request.InstId.Length < 4 || request.InstId.Length > 20)
                return BadRequest("InstId must between 4 and 20 digits.");

            if (request.AccountNumber.Length < 5 || request.AccountNumber.Length > 30)
                return BadRequest("AccountNumber must between 5 and 30 digits.");

            var result = await _zanacoService.VerifyCustomerAsync(request.InstId, request.AccountNumber);

            //await _db.LogAsync("VerifyCustomer", request, result, result.RespCode, result.RespCode == "ZWS-00");

            return Ok(result);
        }

        [HttpPost("bank-transfer")]
        [AllowAnonymous]

        public async Task<IActionResult> BankTransfer([FromBody] ZanacoBankTransferRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DebitAccount) ||
                string.IsNullOrWhiteSpace(request.CreditAccount) ||
                string.IsNullOrWhiteSpace(request.ExternalTranRef) ||
                string.IsNullOrWhiteSpace(request.Amount) ||
                string.IsNullOrWhiteSpace(request.BicCode))
            {
                return BadRequest("Missing required fields.");
            }

            var result = await _zanacoService.SendBankTransferAsync(
                request.DebitAccount,
                request.CreditAccount,
                request.ExternalTranRef,
                request.Amount,
                request.Name,
                request.Address,
                request.BicCode
            );

            return Ok(result);
        }

        [HttpPost]
        [Route("createBatch")]
        [AllowAnonymous]

        public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.BclNumber))
                    return BadRequest("BCL Number is required");

                var result = await _paymentService.CreateBatchFromBCLAsync(request.BclNumber);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        [Authorize(Policy = AuthPolicies.BankCallback)]
        [HttpPost("callback")]
        [ApiExplorerSettings(GroupName = "special")]

        public async Task<IActionResult> Callback([FromBody] PaymentCallbackRequest request)
        {
            try
            {
                await _paymentService.HandleCallbackAsync(request);
                return Ok(new { status_code = 200, message = "success" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status_code = 400, message = ex.Message });
            }
        }

    }



}