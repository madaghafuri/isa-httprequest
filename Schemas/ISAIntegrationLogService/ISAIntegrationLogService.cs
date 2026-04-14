using System;
using System.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using Newtonsoft.Json;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Common;
using Terrasoft.Web.Common;
using Terrasoft.Web.Http.Abstractions;

namespace ISAHttpRequest.ISAIntegrationLogService
{
    public class IntegrationLogService
    {
        private UserConnection userConnection;
		private UserConnection UserConnection {
			get {
				return userConnection ?? (UserConnection)HttpContext.Current.Session["UserConnection"];
			}
		}
        private IntegrationLog integrationLog;
        public IntegrationLogService(string name, string url, string endpoint, string section = "", Guid recordId = default(Guid), string type = "REST", UserConnection userConnection = null)
        {
            if(userConnection != null) {
				this.userConnection = userConnection;
			}

            this.integrationLog = new IntegrationLog() {
                Name = name,
                Url = url,
                Endpoint = endpoint,
                Type = type,
                Section = section,
                Message = string.Empty,
                RecordId = recordId,
                Request = new RequestLog() {
                    Headers = new Dictionary<string, string>(),
                    Cookies = new List<CookieLog>(),
                    QueryString = new Dictionary<string, string>(),
                    Method = string.Empty,
                    Body = string.Empty
                },
                Response = new ResponseLog() {
                    Headers = new Dictionary<string, string>(),
                    Cookies = new List<CookieLog>(),
                    Body = string.Empty,
                    Status = string.Empty,
                    StatusCode = 0
                }
            };
        }

        public IntegrationLogService AddMessage(string message)
        {
            this.integrationLog.Message = message;

            return this;
        }

        public IntegrationLogService AddMethod(HttpMethod method)
        {
            string methodString = string.Empty;
            switch (method) {
                case HttpMethod m when m == HttpMethod.Post:
                    methodString = "POST";
                    break;

                case HttpMethod m when m == HttpMethod.Put:
                    methodString = "PUT";
                    break;

                case HttpMethod m when m == new HttpMethod("PATCH"):
                    methodString = "PATCH";
                    break;

                case HttpMethod m when m == HttpMethod.Delete:
                    methodString = "DELETE";
                    break;

                default:
                    methodString = "GET";
                    break;
            }

            this.integrationLog.Request.Method = methodString;

            return this;
        }
		
		public IntegrationLogService AddMethod(string method)
        {
            this.integrationLog.Request.Method = method;

            return this;
        }

        public IntegrationLogService AddHeaderRequest(string key, string value)
        {
            if(string.IsNullOrEmpty(key)) {
                throw new Exception("Key Header cannot be empty");
            }

            if (this.integrationLog.Request.Headers.ContainsKey(key)) {
                this.integrationLog.Request.Headers[key] = value;
            } else {
                this.integrationLog.Request.Headers.Add(key, value);
            }

            return this;
        }

        public IntegrationLogService AddHeadersRequest(Dictionary<string, string> headers)
        {
            foreach (var item in headers) {
                this.AddHeaderRequest(item.Key, item.Value);
            }

            return this;
        }

        public IntegrationLogService AddCookieRequest(CookieLog cookie)
        {
            return this;
        }

        public IntegrationLogService AddCookiesRequest(List<CookieLog> cookies)
        {
            return this;
        }

        public IntegrationLogService AddQueryStringRequest(string key, string value)
        {
            if(string.IsNullOrEmpty(key)) {
                throw new Exception("Key Query String cannot be empty");
            }

            if (this.integrationLog.Request.QueryString.ContainsKey(key)) {
                this.integrationLog.Request.QueryString[key] = value;
            } else {
                this.integrationLog.Request.QueryString.Add(key, value);
            }

            return this;
        }

        public IntegrationLogService AddQueryStringsRequest(Dictionary<string, string> queryStrings)
        {
            foreach (var item in queryStrings) {
                this.AddQueryStringRequest(item.Key, item.Value);
            }
            
            return this;
        }

        public IntegrationLogService AddBodyRequest(string body)
        {
            this.integrationLog.Request.Body = body;

            return this;
        }

        public IntegrationLogService AddHeaderResponse(string key, string value)
        {
            if(string.IsNullOrEmpty(key)) {
                throw new Exception("Key Header cannot be empty");
            }

            if (this.integrationLog.Response.Headers.ContainsKey(key)) {
                this.integrationLog.Response.Headers[key] = value;
            } else {
                this.integrationLog.Response.Headers.Add(key, value);
            }

            return this;
        }

        public IntegrationLogService AddHeadersResponse(Dictionary<string, string> headers)
        {
            foreach (var item in headers) {
                this.AddHeaderResponse(item.Key, item.Value);
            }

            return this;
        }

        public IntegrationLogService AddCookieResponse(CookieLog cookie)
        {
            return this;
        }

        public IntegrationLogService AddCookiesResponse(List<CookieLog> cookies)
        {
            return this;
        }

        public IntegrationLogService AddBodyResponse(string body)
        {
            this.integrationLog.Response.Body = body;

            return this;
        }

        public IntegrationLogService AddStatusCodeResponse(int code)
        {
            this.integrationLog.Response.StatusCode = code;

            return this;
        }

        public IntegrationLogService AddStatusResponse(string status)
        {
            this.integrationLog.Response.Status = status;

            return this;
        }

        public IntegrationLog Get()
        {
            return this.integrationLog;
        }

        public string GetJson()
        {
            return JsonConvert.SerializeObject(this.integrationLog);
        }

        protected string HeaderToString(Dictionary<string, string> headers)
        {
            return string.Join(Environment.NewLine, headers.Select(kv => kv.Key + "=" + kv.Value).ToArray());
        }

        protected string CookieToString(List<CookieLog> cookies)
        {
            string result = string.Empty;

            return result;
        }

        protected string QueryStringToString(Dictionary<string, string> queryStrings)
        {
            return string.Join(Environment.NewLine, queryStrings.Select(kv => kv.Key + "=" + kv.Value).ToArray());
        }

        protected bool IsSuccess()
        {
            return this.integrationLog.Response.StatusCode >= 200 && this.integrationLog.Response.StatusCode < 300;
        }

        public IntegrationLogService AddStartDate()
        {
            this.integrationLog.StartDate = DateTime.Now;
            return this;
        }

        public IntegrationLogService AddEndDate()
        {
            this.integrationLog.EndDate = DateTime.Now;
            return this;
        }

        public void Save()
        {
			TimeSpan difference = this.integrationLog.EndDate - this.integrationLog.StartDate;
        	string duration = FormatTimeSpan(difference);
			
            new Insert(UserConnection)
                .Into("ISAIntegrationLog")
                .Set("Id", Column.Parameter(Guid.NewGuid()))
                .Set("CreatedOn", Column.Parameter(DateTime.UtcNow))
                .Set("CreatedById", Column.Parameter(UserConnection.CurrentUser.ContactId))
                .Set("Name", Column.Parameter(this.integrationLog?.Name ?? this.integrationLog.Url))
                .Set("ISAUrl", Column.Parameter(this.integrationLog.Url))
                .Set("ISAEndpoint", Column.Parameter(this.integrationLog.Endpoint))
                .Set("ISAType", Column.Parameter(this.integrationLog.Type))
                .Set("ISASuccess", Column.Parameter(this.IsSuccess()))
                .Set("ISARequestHeader", Column.Parameter(this.HeaderToString(this.integrationLog.Request.Headers)))
                .Set("ISARequestQueryString", Column.Parameter(this.QueryStringToString(this.integrationLog.Request.QueryString)))
                .Set("ISARequestCookie", Column.Parameter(this.CookieToString(this.integrationLog.Request.Cookies)))
                .Set("ISAMethod", Column.Parameter(this.integrationLog.Request.Method))
                .Set("ISARequestBody", Column.Parameter(this.integrationLog.Request.Body))
                .Set("ISAResponseHeader", Column.Parameter(this.HeaderToString(this.integrationLog.Response.Headers)))
                .Set("ISAResponseCookie", Column.Parameter(this.CookieToString(this.integrationLog.Response.Cookies)))
                .Set("ISAResponseBody", Column.Parameter(this.integrationLog.Response.Body))
                .Set("ISASection", Column.Parameter(this.integrationLog.Section ?? string.Empty))
                .Set("ISARecordId", Column.Parameter(this.integrationLog.RecordId != Guid.Empty ? this.integrationLog.RecordId.ToString() : string.Empty))
                .Set("ISAStatusCode", Column.Parameter(this.integrationLog.Response.StatusCode))
                .Set("ISAStatus", Column.Parameter(this.integrationLog.Response.Status))
                .Set("ISAMessage", Column.Parameter(this.integrationLog.Message))
				.Set("ISAStartDate", Column.Parameter(this.integrationLog.StartDate))
				.Set("ISAEndDate", Column.Parameter(this.integrationLog.EndDate))
				.Set("ISADuration", Column.Parameter(duration))
            .Execute();
        }
		
		protected string FormatTimeSpan(TimeSpan timeSpan)
		{
			string formattedTime = "";

			if (timeSpan.Hours > 0) {
				formattedTime += $"{timeSpan.Hours}h ";
			}
			
			if (timeSpan.Minutes > 0) {
				formattedTime += $"{timeSpan.Minutes}m ";
			}
			
			if (timeSpan.Seconds > 0) {
				formattedTime += $"{timeSpan.Seconds}s ";
			}
			
			if (timeSpan.Milliseconds > 0) {
				formattedTime += $"{timeSpan.Milliseconds}ms";
			}

			return string.IsNullOrEmpty(formattedTime) ? "0s" : formattedTime.Trim();
		}
    }

    public class IntegrationLog
    {
        public string Name { get; set; }
        public string Section { get; set; }
        public Guid RecordId { get; set; }
        public string Url { get; set; }
        public string Endpoint { get; set; }
        public string Type { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public RequestLog Request { get; set; }
        public ResponseLog Response { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Duration { get; set; }
    }

    public class RequestLog
    {
        public Dictionary<string, string> Headers { get; set; }
        public List<CookieLog> Cookies { get; set; }
        public Dictionary<string, string> QueryString { get; set; }
        public string Body { get; set; }
        public string Method { get; set; }
    }

    public class ResponseLog
    {
        public Dictionary<string, string> Headers { get; set; }
        public List<CookieLog> Cookies { get; set; }
        public string Status { get; set; }
        public int StatusCode { get; set; }
        public string Body { get; set; }
    }

    public class CookieLog
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Domain { get; set; }
        public string Path { get; set; }
        public string Expires { get; set; }
        public bool HttpOnly { get; set; }
        public bool Secure { get; set; }
    }
}