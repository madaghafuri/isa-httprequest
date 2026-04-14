using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Terrasoft.Core;
using Newtonsoft.Json;
// using Microsoft.Extensions.Http;
// using Polly;
// using Polly.Extensions.Http;
using ISAHttpRequest.ISAIntegrationLogService;

namespace ISAHttpRequest.ISAHttpRequest
{
	public class HTTPRequest
	{
		private HttpClient httpClient;
		public CookieContainer CookieContainer = new CookieContainer();
		private Dictionary<string, string> Headers = new Dictionary<string, string>();
		private Dictionary<string, string> QueryStrings = new Dictionary<string, string>();
		private MultipartFormDataContent FormDataContent = new MultipartFormDataContent();
		protected UserConnection userConnection;
		private IntegrationLogService log;
		private string logName;
		private string logSection;
		private Guid logRecordId;
		
		public HTTPRequest(string BaseUrl, UserConnection userConnection = null, HttpClientHandler handler = null)
		{
			this.userConnection = userConnection;

			this.httpClient = new HttpClient(CreateHandler(handler));
			SetBaseUrl(BaseUrl);
		}

		// alternative construct
		// public HTTPRequest(string BaseUrl, UserConnection userConnection, SocketsHttpHandler hanlder = null)
		// {
		// 	var socketHandler = CreateSocketHanlder(handler);
		// 	var retryPolicy = HttpPolicyExtensions
		// 		.HandleTransientHttpError()
		// 		.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
		// 	var pollyHandler = new PolicyHttpMessageHandler(retryPolicy)
		// 	{
		// 		InnerHandler = socketHandler,
		// 	};

		// 	this.httpClient = new HttpClient(pollyHandler);
		// 	SetBaseUrl(BaseUrl);
		// 	this.saveLog = true;
		// }

		// construct for batch request, http client create outside library
		public HTTPRequest(HttpClient HttpClient, UserConnection UserConnection)
		{
			this.httpClient = HttpClient;
			this.userConnection = UserConnection;
		}

        public HttpClientHandler CreateHandler(HttpClientHandler handler)
        {
            if(handler == null) {
                return new HttpClientHandler() {
                    CookieContainer = CookieContainer
                };
            }

            handler.CookieContainer = CookieContainer;
            return handler;
        }

		// protected SocketsHttpHandler CreateSocketHanlder(SocketsHttpHandler handler)
		// {
		// 	if(handler == null) {
        //         return new SocketsHttpHandler() {
        //             CookieContainer = CookieContainer,
		// 			PooledConnectionLifetime = TimeSpan.FromMinutes(15)
        //         };
        //     }

		// 	handler.CookieContainer = CookieContainer;
		// 	handler.PooledConnectionLifetime = TimeSpan.FromMinutes(15);
		// 	return handler;
		// }

        public HTTPRequest SetBaseUrl(string BaseUrl)
        {
            this.httpClient.BaseAddress = new Uri(BaseUrl);
            return this;
        }

        public HTTPRequest SetTimeout(double TimeoutInMinutes)
        {
            this.httpClient.Timeout = TimeSpan.FromMinutes(TimeoutInMinutes);
            return this;
        }
		
		public HTTPRequest SetLogName(string name) 
		{
			this.logName = name;
			return this;
		}

		public HTTPRequest SetLogSection(string section)
		{
			this.logSection = section;
			return this;
		}

		public HTTPRequest SetLogRecordId(Guid recordId)
		{
			this.logRecordId = recordId;
			return this;
		}

		public IntegrationLog GetLog()
		{
			return this.log.Get();
		}

		public string GetLogJson()
		{
			return this.log.GetJson();
		}

		public HTTPRequest AddHeader(string key, string value)
		{
			if(string.IsNullOrEmpty(key)) {
				throw new Exception("Key Header cannot be empty");
			}

			if (this.Headers.ContainsKey(key)) {
				this.Headers[key] = value;
			} else {
				this.Headers.Add(key, value);
			}

			return this;
		}

		public HTTPRequest SetAuthBearer(string token)
		{
			if (this.Headers.ContainsKey("Authorization")) {
				this.Headers["Authorization"] = "Bearer "+token;
			} else {
				this.Headers.Add("Authorization", "Bearer "+token);
			}

			return this;
		}

		public HTTPRequest SetAuthBasic(string username, string password)
		{
			var authenticationString = $"{username}:{password}";
			var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
			
			if (this.Headers.ContainsKey("Authorization")) {
				this.Headers["Authorization"] = "Basic "+base64EncodedAuthenticationString;
			} else {
				this.Headers.Add("Authorization", "Basic "+base64EncodedAuthenticationString);
			}

			return this;
		}

		public HTTPRequest AddQuery(string key, string value)
		{
			if(string.IsNullOrEmpty(key)) {
				throw new Exception("Key Query String cannot be empty");
			}

			if (this.QueryStrings.ContainsKey(key)) {
				this.QueryStrings[key] = value;
			} else {
				this.QueryStrings.Add(key, value);
			}

			return this;
		}
		
		public HTTPRequest AddFile(string key, Stream file, string fileName)
        {
            if (string.IsNullOrEmpty(key)) {
                throw new ArgumentException("Key cannot be empty", nameof(key));
            }

            if (file == null) {
                throw new ArgumentNullException(nameof(file), "File content cannot be null");
            }

            if (string.IsNullOrEmpty(fileName)) {
                throw new ArgumentException("File name cannot be empty", nameof(fileName));
            }

            var fileContent = new StreamContent(file);
            this.FormDataContent.Add(fileContent, key, fileName);
            return this;
        }

		public async Task<Response> Get(string Endpoint, ContentType ContentType = ContentType.Default)
        {
            return await SendRequest(HttpMethod.Get, Endpoint, ContentType, null);
        }
        
        public async Task<Response> Post(string Endpoint, object Data, ContentType ContentType = ContentType.Json)
        {
            return await SendRequest(HttpMethod.Post, Endpoint, ContentType, Data);
        }

        public async Task<Response> Put(string Endpoint, object Data, ContentType ContentType = ContentType.Json)
        {
            return await SendRequest(HttpMethod.Put, Endpoint, ContentType, Data);
        }

        public async Task<Response> Patch(string Endpoint, object Data, ContentType ContentType = ContentType.Json)
        {
            return await SendRequest(new HttpMethod("PATCH"), Endpoint, ContentType, Data);
        }

        public async Task<Response> Delete(string Endpoint, ContentType ContentType = ContentType.Default)
        {
            return await SendRequest(HttpMethod.Delete, Endpoint, ContentType, null);
        }

		private async Task<Response> SendRequest(HttpMethod Method, string Endpoint, ContentType ContentType, object Data)
		{
			var response = new Response();
			
			var log = new IntegrationLogService(
				name: this.logName,
				url: httpClient.BaseAddress.ToString(),
				endpoint: Endpoint,
				section: this.logSection,
				recordId: this.logRecordId,
				type: ContentType != ContentType.Xml ? "REST" : "SOAP",
				userConnection: this.userConnection
			)
			.AddMethod(Method)
			.AddQueryStringsRequest(this.QueryStrings)
			.AddHeadersRequest(this.Headers)
			.AddStartDate();

			var dictFormUrlEncoded = new FormUrlEncodedContent(this.QueryStrings);
			var queryString = await dictFormUrlEncoded.ReadAsStringAsync();
			
			var uri = new Uri(httpClient.BaseAddress, string.IsNullOrEmpty(queryString) ? Endpoint : $"{Endpoint}?{queryString}");
			HttpResponseMessage result = null;
			HttpRequestMessage request = new HttpRequestMessage(Method, string.IsNullOrEmpty(queryString) ? Endpoint : $"{Endpoint}?{queryString}");
			try {
				if(ContentType == ContentType.Json) {
					string jsonString = ToJson(Data);
					log.AddBodyRequest(jsonString);

					HttpContent dataPost = new StringContent(jsonString, Encoding.UTF8, "application/json");
					request.Content = dataPost;
				} else if(ContentType == ContentType.FormData) {
					MultipartFormDataContent dataFormData = ToFormData(Data);

					log.AddBodyRequest(await dataFormData.ReadAsStringAsync());

                    if(this.FormDataContent.Count() > 0) {
                        foreach (var content in this.FormDataContent) {
                            dataFormData.Add(content);
                        }
                    }
                    request.Content = dataFormData;
				} else if(ContentType == ContentType.UrlEncoded) {
					var urlEncodedData = ToUrlEncoded(Data);
					log.AddBodyRequest(await urlEncodedData.ReadAsStringAsync());

					request.Content = urlEncodedData;
				} else if(ContentType == ContentType.Xml) {
					log.AddBodyRequest(XDocument.Parse((string)Data).ToString());

					request.Content = new StringContent((string)Data, Encoding.UTF8, "text/xml");
				}
				
				foreach (var header in Headers) {
					request.Headers.Add(header.Key, header.Value);
				}
				
				result = await httpClient.SendAsync(request);

				response.Body = await result.Content.ReadAsStringAsync();
				response.Cookies = this.CookieContainer.GetCookies(uri).Cast<Cookie>();
				response.Headers = result.Headers;
				response.StatusCode = result.StatusCode.ToString();
				response.StatusCodeInt = (int)result.StatusCode;
				response.IsSuccessStatusCode = result.IsSuccessStatusCode;
				response.Success = result.IsSuccessStatusCode;

				log.AddStatusCodeResponse(response.StatusCodeInt)
					.AddStatusResponse(System.Web.HttpWorkerRequest.GetStatusDescription((int)result.StatusCode))
					.AddBodyResponse(PrettyResponseBody(response.Body, ContentType))
					.AddHeadersResponse(result.Headers.ToDictionary(kv => kv.Key, kv => string.Join(" ", kv.Value)));
			}
			catch (HttpRequestException e) {
				response.Error = "Request error: "+e.Message+" - "+e.InnerException.Message;
				response.Success = false;
				
				log.AddMessage(response.Error);
			}
			catch (TaskCanceledException e) {
				response.Error = "Request timeout: " + e.Message;
				response.Success = false;

				log.AddMessage(response.Error);
			}
			catch (Exception e) {
				response.Error = "An unexpected error occurred: "+e.Message;
				response.Success = false;

				log.AddMessage(response.Error);
			} finally {
				this.Headers = new Dictionary<string, string>();
				this.QueryStrings = new Dictionary<string, string>();
				this.FormDataContent = new MultipartFormDataContent();
				
				log.AddEndDate();
				log.Save();

				this.log = log;

				this.logName = string.Empty;
				this.logSection = string.Empty;
				this.logRecordId = Guid.Empty;
			}

			return response;
		}
		
		private string PrettyResponseBody(string response, ContentType ContentType)
		{
			if(ContentType == ContentType.Json) {
				try {
					dynamic parsedJson = JsonConvert.DeserializeObject(response);
					return ToJson(parsedJson);					
				} catch (Exception) {

				}

				return response;
			} else if(ContentType == ContentType.Xml) {
				return XDocument.Parse(response).ToString();
			}

			return response;
		}

		public static string ToJson(object Data)
		{
			if(Data == null) {
				return string.Empty;
			}

			try {
				return JsonConvert.SerializeObject(
					Data, 
					Newtonsoft.Json.Formatting.Indented, 
					new JsonSerializerSettings {
    					DateFormatHandling = DateFormatHandling.MicrosoftDateFormat
					}
				);
			} catch (Exception e) {
				throw new Exception("Error convert data to Json: "+ e.Message);
			}
		}

		public static MultipartFormDataContent ToFormData(object Data)
		{
			if (Data == null) {
				return new MultipartFormDataContent();
			}

			if (Data is Dictionary<string, string> dictionaryData) {
				return ToFormData(dictionaryData);
			}

			try {
				var formDataContent = new MultipartFormDataContent();

				Type dataType = Data.GetType();
				foreach (var property in dataType.GetProperties()) {
					string name = property.Name;
					string value = property.GetValue(Data)?.ToString() ?? string.Empty;
					formDataContent.Add(new StringContent(value), name);
				}

				return formDataContent;
			} catch (Exception e) {
				throw new Exception("Error convert data to FormData: "+ e.Message);
			}
		}

		public static MultipartFormDataContent ToFormData(Dictionary<string, string> Data)
		{
			var formDataContent = new MultipartFormDataContent();
			if (Data == null) {
				return formDataContent;
			}

			foreach (var item in Data) {
				try {
					formDataContent.Add(new StringContent(item.Value), item.Key);
				}
				catch (Exception e) {
					throw new Exception($"Error convert Dictionary to FormData. {item.Key} is Error: "+e.Message);
				}
			}

			return formDataContent;
		}

		public static FormUrlEncodedContent ToUrlEncoded(object Data)
		{
			var formData = new List<KeyValuePair<string, string>>();
			if (Data == null) {
				return new FormUrlEncodedContent(formData);
			}

			if (Data is Dictionary<string, string> dictionaryData) {
				return ToUrlEncoded(dictionaryData);
			}

			Type dataType = Data.GetType();
			foreach (var property in dataType.GetProperties()) {
				string name = property.Name;
				string value = property.GetValue(Data)?.ToString() ?? string.Empty;
				formData.Add(new KeyValuePair<string, string>(name, value));
			}

			return new FormUrlEncodedContent(formData);
		}

		public static FormUrlEncodedContent ToUrlEncoded(Dictionary<string, string> Data)
		{
			var formData = new List<KeyValuePair<string, string>>();
			if (Data == null) {
				return new FormUrlEncodedContent(formData);
			}

			foreach (var item in Data) {
				try {
					formData.Add(new KeyValuePair<string, string>(item.Key, item.Value));
				} catch (Exception e) {
					throw new Exception($"Error convert Dictionary to UrlEncoded. {item.Key} is Error: "+e.Message);
				}
			}

			return new FormUrlEncodedContent(formData);
		}

		public static string XmlToString<T>(object xml)
		{		
			var serializer = new XmlSerializer(typeof(T));
			var settings = new XmlWriterSettings
			{
				Encoding = Encoding.UTF8,
				Indent = true,
				OmitXmlDeclaration = false,
			};
			var builder = new StringBuilder();
			using (var writer = XmlWriter.Create(builder, settings))
			{
				if(xml.GetType().GetProperty("xmlns") != null) {
					serializer.Serialize(writer, xml, (XmlSerializerNamespaces)xml.GetType().GetProperty("xmlns").GetValue(xml, null));
				} else {
					serializer.Serialize(writer, xml);
				}
			}

			return builder.ToString();
		}

		public static T XmlToObject<T>(string xml)
		{
			T result;
			XmlSerializer serializer = new XmlSerializer(typeof(T));
			using (TextReader reader = new StringReader(xml))
			{
				result = (T)serializer.Deserialize(reader);
			}

			return result;
		}
		
		public static string UnescapeXMLValue(string xmlString)
		{
			if (xmlString == null)
				throw new ArgumentNullException("xmlString");

			return xmlString.Replace("&apos;", "'").Replace("&quot;", "\"").Replace("&gt;", ">").Replace("&lt;", "<").Replace("&amp;", "&");
		}

		public static string EscapeXMLValue(string xmlString)
		{
			if (xmlString == null)
				throw new ArgumentNullException("xmlString");

			return xmlString.Replace("&","&amp;").Replace("'","&apos;").Replace("\"", "&quot;").Replace(">","&gt;").Replace("<","&lt;");
		}

		public static string GetHeader(HttpResponseHeaders headers, string key)
		{
			IEnumerable<string> values;
            if (headers.TryGetValues(key, out values)) {
                return values.First();
            }

			return string.Empty;
		}
	}

	public enum ContentType
	{
		Json,
		UrlEncoded,
		FormData,
		Xml,
		Default
	}
	
	public class Response
	{
		public bool Success { get; set; }
		public string Error { get; set; }
		public string StatusCode { get; set; }
		public int StatusCodeInt { get; set; }
		public bool IsSuccessStatusCode { get; set; }
		public string Body { get; set; }
		public IEnumerable<Cookie> Cookies { get; set; }
		public HttpResponseHeaders Headers { get; set; }
	}
}