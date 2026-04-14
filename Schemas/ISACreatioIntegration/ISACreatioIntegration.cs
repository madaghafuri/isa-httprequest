using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Terrasoft.Core;
using SysSettings = Terrasoft.Core.Configuration.SysSettings;

namespace ISAHttpRequest.ISAHttpRequest
{
	public class CreatioIntegration : HTTPRequest
	{
		private string username;
		private string UserName
		{
			get
			{
				return username ?? "Supervisor";
			}
		}

		private string userPassword;
		private string UserPassword
		{
			get
			{
				return userPassword ?? "Supervisor";
			}
		}
		
		private string url;
		private string Url
		{
			get
			{
				return url;
			}
		}
		private int LoginAttempts = 3;
		private string BPMCSRF = string.Empty;
		private string LoginUrl = "ServiceModel/AuthService.svc/Login";
		private string RestUrl = "0/rest/";
		private string section;
		private Guid recordId;
		public CreatioIntegration(string Url, string UserName, string UserPassword, UserConnection UserConnection) : base(Url, UserConnection)
		{
			this.url = Url;
			this.username = UserName;
			this.userPassword = UserPassword;
		}

		public CreatioIntegration(string Url, string UserName, string UserPassword, UserConnection UserConnection, string Section, Guid RecordId) : base(Url, UserConnection)
		{
			this.url = Url;
			this.username = UserName;
			this.userPassword = UserPassword;

			this.section = Section;
			this.recordId = RecordId;
		}
		
		public async Task<bool> Login()
		{
			if(!string.IsNullOrEmpty(this.section)) {
				this.SetLogSection(this.section);
			}

			if(this.recordId != null && this.recordId != Guid.Empty) {
				this.SetLogRecordId(this.recordId);
			}

			var data = new {
				UserName = this.UserName,
				UserPassword = this.UserPassword
			};
			var req = await this
				.SetLogName("Creatio Authentication")
				.AddHeader("Accept", "application/json")
				.AddHeader("ForceUseSession", "true")
				.Post(LoginUrl, data);
				
			if(!req.Success || !string.IsNullOrEmpty(req.Error)) {
				if(!string.IsNullOrEmpty(req.Error)) {
					throw new Exception("Login failed: "+req.Error);
				}

				if(!string.IsNullOrEmpty(req.Body)) {
					throw new Exception("Login failed: "+req.Body);
				}

				throw new Exception(req.StatusCode);
			}

			var res = JsonConvert.DeserializeObject<LoginResponse>(req.Body);
			if(res.Code != 0) {
				throw new Exception("Login failed: "+res.Message);
			}
			
			this.BPMCSRF = req.Cookies.FirstOrDefault(cookie => cookie.Name == "BPMCSRF")?.Value;

			return true;
		}
		
		public async Task<Response> Rest(string Method, string Endpoint, dynamic Data = null)
		{
			var result = new Response();

			int attempts = 0;
			while (attempts < LoginAttempts)
			{
				if(!string.IsNullOrEmpty(this.section)) {
					this.SetLogSection(this.section);
				}

				if(this.recordId != null && this.recordId != Guid.Empty) {
					this.SetLogRecordId(this.recordId);
				}

				string url = RestUrl + Endpoint;
				var req = this
					.SetLogName($"Creatio Rest API: {Endpoint}")
					.AddHeader("BPMCSRF", this.BPMCSRF)
					.AddHeader("Accept", "application/json")
					.AddHeader("ForceUseSession", "true");

				switch (Method.ToLower())
				{
					case "post":
						result = await req.Post(url, Data);
						break;

					case "put":
						result = await req.Put(url, Data);
						break;

					case "patch":
						result = await req.Patch(url, Data);
						break;

					case "delete":
						result = await req.Delete(url);
						break;

					case "get":
					default:
						result = await req.Get(url);
						break;
				}
								
				if(result.Success) {
					return result;
				}
				
				attempts++;
				await Login();
			}

			return result;
		}
	}

	public class LoginResponse
	{
		public int Code { get; set; }
		public string Message { get; set; }
		public LoginException Exception { get; set; }
		public string PasswordChangeUrl { get; set; }
		public string RedirectUrl { get; set; }
		public string UserType { get; set; }
	}

	public class LoginException
	{
		public string HelpLink { get; set; }
		public string InnerException { get; set; }
		public string Message { get; set; }
		public string StackTrace { get; set; }
		public string Type { get; set; }
	}
}