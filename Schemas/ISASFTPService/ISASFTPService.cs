using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using Terrasoft.Configuration;
using Newtonsoft.Json;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Common;
using Terrasoft.Web.Common;
using Terrasoft.Web.Http.Abstractions;
using Renci.SshNet;
using Renci.SshNet.Sftp;

namespace ISAHttpRequest.ISASFTPService
{
    public class SFTPService : IDisposable
    {
        private UserConnection userConnection;
		private UserConnection UserConnection {
			get {
				return userConnection ?? (UserConnection)HttpContext.Current.Session["UserConnection"];
			}
		}

        private SftpClient client;
        private string host;
        private string username;
        private string password;

        public SFTPService(string Host, string Username, string Password, UserConnection userConnection = null) 
        {
            if(userConnection != null) {
                this.userConnection = userConnection;
            }

            this.client = new SftpClient(Host, Username, Password);
            this.Connect();
        }

        public void Connect()
        {
            this.client.Connect();
        }

        public void Disconnect()
        {
            this.client.Disconnect();
        }   

        public virtual void CreateFolder()
        {

        }

        public virtual void Upload()
        {

        }

        public virtual void MoveFile(string SourcePath, string DestinationPath)
        {
            try {
                this.client.RenameFile(SourcePath, DestinationPath);
            } catch(Exception e) {
                throw new Exception($"Move file from {SourcePath} to {DestinationPath} fail. "+e.Message);
            }
        }

        public virtual void UploadFromAttachment(string SchemaName, Guid RecordId)
        {
            
        }

        public virtual List<SftpFile> ListDirectory(string Path, bool IsFileOnly = true)
        {
            var directories = new List<SftpFile>();
            try {
                var files = this.client.ListDirectory(Path);
                directories = IsFileOnly ? 
                    files.Where(item => !item.IsDirectory && item.IsRegularFile).ToList() : files.ToList();
            } catch(Exception e) {
                throw new Exception($"Get List Directory from {Path} fail. "+e.Message);
            }

            return directories;
        }

        public virtual Stream Download(string Path)
        {
            try {
                MemoryStream fileStream = new MemoryStream();
                this.client.DownloadFile(Path, fileStream);
                fileStream.Position = 0;

                return fileStream;
            } catch(Exception e) {
                throw new Exception($"Download file from {Path} fail. "+e.Message);
            }

            return null;
        }

        public virtual void SaveToAttachment(string Path, string SchemaName)
        {
            try {
                Stream ReceiveStream = this.Download(Path);
    		
                byte[] buffer = new byte[16*1024];
                using (MemoryStream ms = new MemoryStream()) {
                    int read;
                    while ((read = ReceiveStream.Read(buffer, 0, buffer.Length)) > 0) {
                        ms.Write(buffer, 0, read);
                    }
                    
                    string fileName = Path.Split('/').LastOrDefault();
                    var entity = UserConnection.EntitySchemaManager.GetInstanceByName(SchemaName);
                    var fileEntity = entity.CreateEntity(UserConnection);
                    fileEntity.SetDefColumnValues();
                    fileEntity.SetColumnValue("TypeId", "529bc2f8-0ee0-df11-971b-001d60e938c6");
                    fileEntity.SetColumnValue("Name", fileName);
                    fileEntity.SetColumnValue("Data", ms.ToArray());
                    fileEntity.Save();
                }
            } catch (Exception e) {
                throw new Exception($"Save file from {Path} to {SchemaName} attachment fail. "+e.Message);
            }
        }

        public virtual void SaveToDirectory(string Path, string ToDirectory)
        {
            try {
                using (var fs = System.IO.File.OpenWrite(ToDirectory)) {
                    this.client.DownloadFile(Path, fs);
                }
            } catch(Exception e) {
                throw new Exception($"Save file {Path} to directory {ToDirectory} fail. "+e.Message);
            }
        }

        public void Dispose()
        {
            this.client.Dispose();
        }
    }
}