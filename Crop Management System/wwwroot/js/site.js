//var baseUrl = 'https://portal.fra.org.zm:8020/';
//var baseUrl = 'http://localhost:8020/';
var baseUrl = 'https://localhost:44361/';
//var baseUrl = 'http://localhost/';


//highlights selected page in menu
(function ($) {
    "use strict";

    // Add active state to sidbar nav links
    var path = window.location.href; // because the 'href' property of the DOM element is the absolute path
    $("#layoutSidenav_nav .sb-sidenav a.nav-link").each(function () {
        if (this.href === path) {
            $(this).addClass("active");
        }
    });

    // Toggle the side navigation
    $("#sidebarToggle").on("click", function (e) {
        e.preventDefault();
        $("body").toggleClass("sb-sidenav-toggled");
    });
})(jQuery);

$(document).ready(function () {
    try {

        //progress inidcator
        NProgress.configure({
            parent: '#cfluid',
            trickleRate: 0.02,
            trickleSpeed: 300
        });
        NProgress.start();

        //start tabled
        //$('#dataTable').DataTable();

        //image handler
        //add image to image after select
        document.getElementById('filePath').onchange = function (evt) {
            var tgt = evt.target || window.event.srcElement,
                files = tgt.files;

            // FileReader support
            if (FileReader && files && files.length) {
                var fr = new FileReader();
                fr.onload = function () {
                    document.getElementById('imgSource').src = fr.result;
                }
                fr.readAsDataURL(files[0]);
            }
        }
    } catch (error) {
        //console.error('Data table init failure');
    }
});

//generate colors
function generateColor() {
    var colorArray = [];
    for (var i = 0; i < 30; i++) {
        var colorGen = getRandomColor();
        colorArray.push(colorGen);
    }
    return colorArray;
}

//display main body
function displayMainBody() {
    NProgress.done();
    $('#loading').hide();
    $("#mainBody").fadeIn().removeClass('d-none');
}

//convert float to money format
function converToMoneyFormat(value) {
    var formatter = new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'ZMW',
        currencyDisplay: 'symbol',
        minimumFractionDigits: 2,
    });
    var money = formatter.format(value);
    return money;
}

//generate random colors
function getRandomColor(num) {
    var letters = '0123456789ABCDEF';
    var color = '#';
    for (var i = 0; i < 6; i++) {
        color += letters[Math.floor(Math.random() * 16)];
    }
    return color;
}

//get value of day int
function getDayValue(value) {
    var day;
    switch (value) {
        case 0:
            day = "Sun";
            break;
        case 1:
            day = "Mon";
            break;
        case 2:
            day = "Tue";
            break;
        case 3:
            day = "Wed";
            break;
        case 4:
            day = "Thur";
            break;
        case 5:
            day = "Fri";
            break;
        case 6:
            day = "Sat";
    }
    return day;
}

//get status color
function getStatusColor(value) {
    var status;
    switch (value) {
        case "Active":
            status = "text-success";
            break;
        case "Deactivated":
            status = "text-danger";
            break;
        case "On Hold":
            status = "text-warning";
            break;
    }
    return status;
}

//get date from timestamp
function convertTimeStampToDate(value) {
    var data = new Date(value);
    var utc = data.toUTCString();
    return newData = utc.slice(8, 12) + utc.slice(5, 8) + utc.slice(17, 22);
}

function spinnerHandler(id) {
    var element = document.getElementById(id);
    var isHidden = element.classList.contains("d-none");
    if (isHidden) {
        $(`#${id}`).removeClass("d-none");
    } else {
        $(`#${id}`).addClass("d-none");
    }
}

function getDateValue(value) {
    var now = new Date(value);
    var day = ("0" + now.getDate()).slice(-2);
    var month = ("0" + (now.getMonth() + 1)).slice(-2);
    var today = now.getFullYear() + "-" + (month) + "-" + (day);
    return today;
}

//silmulates async call
async function simulateAsycCall() {
    await new Promise(r => setTimeout(r, 1000));
}

//Send mail
async function sendMail(email) {
    await makeGetRequest(`/Views/Admins/AdminsCreation?handler=SendMail&email=${email}`).then(async response => {
        console.log(response);
        if (response != null) {
            if (response.error) {
                alertify.error("Error while sending email")
            } else {
                alertify.success("Mail Sent")
            }
        }
    });
}

//get value from url
function getUrlValue(url, value) {
    var url = new URL(url);
    var c = url.searchParams.get(value);
    return c;
}

//set cookies
function setCookie(cname, cvalue, exdays) {
    const d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    let expires = "expires=" + d.toUTCString();
    document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/";
}

//get cookie
function getCookie(cname) {
    let name = cname + "=";
    let decodedCookie = decodeURIComponent(document.cookie);
    let ca = decodedCookie.split(';');
    for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

//deletes all set cookies
function deleteAllCookies() {
    var cookies = document.cookie.split(";");
    for (var i = 0; i < cookies.length; i++) {
        var cookie = cookies[i].trim();
        var eqPos = cookie.indexOf("=");
        var name = eqPos > -1 ? cookie.substr(0, eqPos) : cookie;
        document.cookie = name + "=;expires=Thu, 01 Jan 1970 00:00:00 GMT";
    }
    document.cookie.split(";").forEach(function (c) { document.cookie = c.replace(/^ +/, "").replace(/=.*/, "=;expires=" + new Date().toUTCString() + ";path=/"); });
}

//get select value 
function getSelectValue(id, value) {
    try {
        var list = document.getElementById(id).options;
        for (var i = 0; i < list.length; i++) {
            if (list[i].text.includes(value.trim())) {
                list[i].selected = true;
            }
        }
    } catch (error) {
        //console.error(error);
    }
}

// ===================== JWT auth =====================
// Same flow as the MedicalCenter front end: the portal login saves an access token and a refresh token;
// every API call sends "Authorization: Bearer {token}"; an expired token is refreshed first, and a 401 is
// refreshed once and the call sent again. When the session cannot be refreshed the user goes back to /Login.

var AuthStorageKeys = {
    AUTH_TOKEN: 'authToken',
    AUTH_TOKEN_EXPIRY: 'authTokenExpiry',
    REFRESH_TOKEN: 'refreshToken',
    REFRESH_TOKEN_EXPIRY: 'refreshTokenExpiry'
};

// Saves the tokens of a login or refresh response ({ token, tokenExpiry, refreshToken, refreshTokenExpiry }).
function saveAuthTokens(tokens) {
    if (!tokens || !tokens.token) return;
    localStorage.setItem(AuthStorageKeys.AUTH_TOKEN, tokens.token);
    localStorage.setItem(AuthStorageKeys.AUTH_TOKEN_EXPIRY, tokens.tokenExpiry || '');
    localStorage.setItem(AuthStorageKeys.REFRESH_TOKEN, tokens.refreshToken || '');
    localStorage.setItem(AuthStorageKeys.REFRESH_TOKEN_EXPIRY, tokens.refreshTokenExpiry || '');
}

function clearAuthTokens() {
    Object.keys(AuthStorageKeys).forEach(function (k) { localStorage.removeItem(AuthStorageKeys[k]); });
}

function getAuthToken() {
    return localStorage.getItem(AuthStorageKeys.AUTH_TOKEN);
}

// True when the date (ISO text from the API, in UTC) is missing or less than 30 seconds away.
function isAuthDateExpired(isoDate) {
    if (!isoDate) return true;
    var text = /Z$|[+-]\d\d:\d\d$/.test(isoDate) ? isoDate : isoDate + 'Z';
    var time = new Date(text).getTime();
    return isNaN(time) || time - 30000 <= Date.now();
}

function hasValidRefreshToken() {
    return !!localStorage.getItem(AuthStorageKeys.REFRESH_TOKEN)
        && !isAuthDateExpired(localStorage.getItem(AuthStorageKeys.REFRESH_TOKEN_EXPIRY));
}

// One refresh at a time: calls made while a refresh is running wait for it.
var authRefreshInProgress = null;

function refreshAuthTokens() {
    if (!authRefreshInProgress) {
        authRefreshInProgress = fetch(baseUrl + 'api/auth/refresh', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Accept': 'application/json' },
            body: JSON.stringify({ refreshToken: localStorage.getItem(AuthStorageKeys.REFRESH_TOKEN) })
        })
            .then(function (response) {
                if (response.ok) return response.json();
                if (response.status === 401) clearAuthTokens(); // the session has ended
                return null;
            })
            .then(function (tokens) {
                if (tokens && tokens.token) {
                    saveAuthTokens(tokens);
                    return tokens.token;
                }
                return null;
            })
            .catch(function (error) {
                console.error('ERROR on refreshAuthTokens: ' + error);
                return null;
            })
            .finally(function () { authRefreshInProgress = null; });
    }
    return authRefreshInProgress;
}

// The access token to send now: refreshed first when it has expired.
async function getValidAuthToken() {
    var token = getAuthToken();
    if (token && isAuthDateExpired(localStorage.getItem(AuthStorageKeys.AUTH_TOKEN_EXPIRY)) && hasValidRefreshToken()) {
        token = await refreshAuthTokens();
    }
    return token;
}

// Clears the session and goes back to the login page, which returns to this page after the login.
function endAuthSession() {
    clearAuthTokens();
    deleteAllCookies();
    location.href = "/Login?returnUrl=" + encodeURIComponent(location.pathname + location.search);
}

// Page guard (like MedicalCenter's AuthGuard): a page opens only with a live session.
// The access token is refreshed first when it has expired; with no way to refresh, the user goes to /Login.
async function ensureAuthSession() {
    var token = getAuthToken();
    if (token && !isAuthDateExpired(localStorage.getItem(AuthStorageKeys.AUTH_TOKEN_EXPIRY))) return true;
    if (hasValidRefreshToken() && await refreshAuthTokens()) return true;
    endAuthSession();
    return false;
}

// The page to open after the login: the "returnUrl" of the login page when it is a page of this site.
function getLoginReturnUrl(defaultUrl) {
    var returnUrl = new URLSearchParams(location.search).get('returnUrl');
    var isLocalPage = returnUrl && returnUrl.charAt(0) === '/' && returnUrl.charAt(1) !== '/' && returnUrl.charAt(1) !== '\\';
    return isLocalPage && !/^\/Login/i.test(returnUrl) ? returnUrl : defaultUrl;
}

// fetch() with the access token. Use it for every call to the API.
async function authFetch(url, options) {
    options = options || {};

    var send = function (accessToken) {
        var headers = new Headers(options.headers || {});
        if (accessToken) headers.set('Authorization', 'Bearer ' + accessToken);
        return fetch(url, Object.assign({}, options, { headers: headers }));
    };

    var token = await getValidAuthToken();
    var response = await send(token);

    if (response.status === 401) {
        var newToken = hasValidRefreshToken() ? await refreshAuthTokens() : null;
        if (!newToken) {
            endAuthSession();
            return response;
        }
        response = await send(newToken);
        if (response.status === 401) endAuthSession();
    }
    return response;
}

// Ends the refresh token on the API (best effort), then clears the session.
async function logoutAuthSession() {
    var refreshToken = localStorage.getItem(AuthStorageKeys.REFRESH_TOKEN);
    if (refreshToken) {
        try {
            await fetch(baseUrl + 'api/auth/logout', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ refreshToken: refreshToken })
            });
        } catch (error) {
            console.error('ERROR on logoutAuthSession: ' + error);
        }
    }
    clearAuthTokens();
}
// =================== end JWT auth ===================

//make get requests
async function makeGetRequest(url) {
    var headers = new Headers();
    headers.append('Content-Type', 'application/json');
    headers.append('Accept', 'application/json');
    headers.append('Access-Control-Allow-Origin', '*');

    var requestOptions = {
        method: 'GET',
        headers: headers,
        redirect: 'follow'
    };

    return await authFetch(url, requestOptions)
        .then(response => response.json())
        .then(result => {
            return result;
        })
        .catch(error => console.error(`ERROR on GetRequest \nURL: ${url} \nMessage: ${error}`));
}

//make post call
async function makePostRequest(body, url) {
    var headers = new Headers();
    headers.append('Content-Type', 'application/json');
    headers.append('Accept', 'application/json');

    var requestOptions = {
        method: 'POST',
        body: JSON.stringify(body),
        headers: headers,
        redirect: 'follow'
    };

    return await authFetch(url, requestOptions)
        .then(response => response.json())
        .then(result => { return result; })
        .catch(error => console.error(`ERROR on PostRequest \nURL: ${url} \nMessage: ${error}`));
}

async function makePostFormRequest(body, url) {
    var headers = new Headers();
    headers.append('Content-Type', 'multipart/form-data');

    var requestOptions = {
        method: 'POST',
        body: body
    };

    return await authFetch(url, requestOptions)
        .then(response => response.json())
        .then(result => { return result; })
        .catch(error => console.error(`ERROR on makePostFormRequest \nURL: ${url} \nMessage: ${error}`));
}



function padZero(number) {
    return number < 10 ? '0' + number : number;
}

function formatNumber(value) {
    if (!isNaN(value)) {
        const roundedValue = Math.round(value * 100) / 100;
        return roundedValue.toFixed(2);
    } else {
        return '0.00';
    }
}

function formatCurrency(amount, currencyCode = 'ZMW') {
    const formatter = new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: currencyCode,
    });

    const parts = formatter.formatToParts(amount);
    let formattedNumber = '';
    for (const part of parts) {
        if (part.type !== 'currency') {
            formattedNumber += part.value.replace(',', '') + ' ';
        }
    }
    return formattedNumber.trim();
}
function noBreak(inputString) {
    // Replace spaces with non-breaking spaces
    return inputString.replace(/ /g, '&nbsp;');
}

function capitalizeName(name) {
    const words = name.split(' ');
    const capitalizedWords = words.map(word => {
        if (word.length > 0) {
            return word.charAt(0).toUpperCase() + word.slice(1).toLowerCase();
        } else {
            return '';
        }
    });
    return capitalizedWords.join(' ');
}






