using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    public class NotificationController : BaseController
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();
        public NotificationController(IDataService db)
        {

            _db = db;
        }
            [HttpGet]
        [Route("getUnreadNotificationsCount")]
        public async Task<ActionResult> GetUnreadNotificationsCount(int userId)
        {
            try
            {
                var count = await _db.NotificationsGetUnreadCount(userId);
                return _response.getResponse(count, "");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getNotifications")]
        public async Task<ActionResult> GetNotifications(int userId)
        {
            try
            {
                var notifications = await _db.NotificationsGetByUser(userId);
                return _response.getResponse(notifications, "");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("markNotificationsAsRead")]
        public async Task<ActionResult> MarkNotificationsAsRead([FromBody] int userId)
        {
            try
            {
                await _db.NotificationMarkAsRead(userId);
                return _response.getResponse("Notifications marked as read", "");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}
