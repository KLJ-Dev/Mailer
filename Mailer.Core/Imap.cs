using System;
using System.Collections;
using System.IO;
using System.Xml;
using System.Web;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
//using 

namespace Mailer
{
    /// <summary>
	/// Imap class implementes IMAP client API
	/// </summary>
	internal class Imap :  ImapBase
	{
		/// <summary>
		/// If user has logged in to his mailbox.
		/// </summary>
		private bool   m_bIsLoggedIn = false;
		/// <summary>
		/// Mailbox (Folder) name. Default INBOX.
		/// </summary>
        private string m_sMailboxName = "INBOX";
		/// <summary>
		/// If folder is selected.
		/// </summary>
        private bool m_bIsFolderSelected = false;
		/// <summary>
		/// if folder is examined.
		/// </summary>
        private bool m_bIsFolderExamined = false;
		/// <summary>
		/// Total number of messages in mailbox.
		/// </summary>
        private int m_nTotalMessages = 0;
		/// <summary>
		/// Number of recent messages in mailbox.
		/// </summary>
        private int m_nRecentMessages = 0;
		/// <summary>
		/// First unseen message UID
		/// </summary>
        private int m_nFirstUnSeenMsgUID = -1;
		
		
/// <summary>
///  Login to specified Imap host and default port (143)
/// </summary>
/// <param name="sHost">Imap Server name</param>
/// <param name="sUserId">User's login id</param>
/// <param name="sPassword">User's password</param>
        public void Login(string sHost, string sUserId, string sPassword)
        {
            try
            {
                Login(sHost, IMAP_DEFAULT_PORT, sUserId, sPassword,false);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

	    /// <summary>
	    /// Login to specified Imap host and port
	    /// </summary>
	    /// <param name="sHost">Imap server name</param>
	    /// <param name="nPort">Imap server port</param>
	    /// <param name="sUserId">User's login id</param>
	    /// <param name="sPassword">User's password</param>
	    /// <param name="sslEnabled"> </param>
	    /// <exception cref="IMAP_ERR_LOGIN"
	    /// <exception cref="IMAP_ERR_INVALIDPARAM"
	    public void Login(string sHost, ushort nPort, string sUserId, string sPassword, bool sslEnabled)//=false ) 
		{
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			ImapException e_login   = new ImapException (ImapException.ImapErrorEnum.IMAP_ERR_LOGIN, m_sUserId);
			ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			
			if (sHost.Length == 0) 
			{
				Log (LogTypeEnum.ERROR, "Invalid m_sHost name");
				throw e_invalidparam;
			}

			if (sUserId.Length == 0)
			{
				Log (LogTypeEnum.ERROR, "Invalid m_sUserId");
				throw e_invalidparam;
			}

			if (sPassword.Length == 0)
			{
				Log (LogTypeEnum.ERROR, "Invalid Password");
				throw e_invalidparam;
			}
			if (m_bIsConnected) 
			{
				if (m_bIsLoggedIn)
				{
					if (m_sHost == sHost && m_nPort == nPort)
					{
						if (m_sUserId == sUserId &&
							m_sPassword == "\"" + sPassword + "\"" ) 
						{
							Log (LogTypeEnum.INFO, "Connected and Logged in already");
							return;
						}
						else
							LogOut();
					}
					else Disconnect();
				}
			}
				
			m_bIsConnected = false;
			m_bIsLoggedIn = false;
			/////////////////////////기초정보 검토 후 try 문 시작/////////////////////////////////////////
			try 
			{
                eImapResponse = Connect(sHost, nPort, sslEnabled);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					m_bIsConnected = true;
				}
				else return;
			}
			catch (Exception e)
			{
				throw e;
			}
			
			ArrayList asResultArray = new ArrayList();
			string sCommand = IMAP_LOGIN_COMMAND;
			sCommand += " " + sUserId + " " + "\"" + sPassword + "\"";
			sCommand += IMAP_COMMAND_EOL;
            //sCommand += IMAP_CAPABILITY_COMMAND + IMAP_COMMAND_EOL; //" ENABLE UTF8=ACCEPT"+ IMAP_COMMAND_EOL;
			try
			{
				eImapResponse = SendAndReceive(sCommand, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					m_bIsLoggedIn = true;
					m_sUserId = sUserId;
					m_sPassword = "\"" + sPassword + "\"";
				}
				else throw e_login;
				
			}
			catch (Exception e)
			{
				throw e;
			}
		}

/// <summary>
/// Logout the user: It logout the user and disconnect the connetion from IMAP server.
/// </summary>
		public void LogOut() 
		{
			if (m_bIsLoggedIn)
			{
				ImapResponseEnum eImapResponse;
				ArrayList asResultArray = new ArrayList();
				string sCommand = IMAP_LOGOUT_COMMAND;
				sCommand += IMAP_COMMAND_EOL;
				try
				{
					eImapResponse = SendAndReceive(sCommand, ref asResultArray);
				}
				catch (Exception e)
				{
					Disconnect();
					m_bIsLoggedIn = false;
					throw e;
				}
				Disconnect();
				m_bIsLoggedIn = false;
			}
		}
        /// <summary>
        /// Capability 명령어 : 서버의 기능 목록을 반환합니다(예: 지원되는 인증 메커니즘 및 지원되는 IMAP 확장).
        /// </summary>
      new  public void Capability()
        {
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, "sent");
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

            ArrayList asResultArray = new ArrayList();
            string sCommand = IMAP_CAPABILITY_COMMAND + IMAP_COMMAND_EOL;// " IMAP4rev1 UIDPLUS[...] ENABLE UTF8=ACCEPT" + IMAP_COMMAND_EOL;

            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {

                    //foreach (string FolderName in asResultArray)
                    //{
                    //    Console.WriteLine(FolderName);
                    //}
                }
                else throw e_select;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public void ENABLE()
        {
            //ENABLE CONDSTORE
             ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, "sent");
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

            ArrayList asResultArray = new ArrayList();
            string sCommand = "ENABLE CONDSTORE UTF8=ACCEPT " + IMAP_COMMAND_EOL;// " IMAP4rev1 UIDPLUS[...] ENABLE UTF8=ACCEPT" + IMAP_COMMAND_EOL;

            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {

                    //foreach (string FolderName in asResultArray)
                    //{
                    //    Console.WriteLine(FolderName);
                    //}
                }
                else throw e_select;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 폴더의 모든 메세지를 출력합니다.
        /// </summary>
        /// <param name="sFolder"></param>
        public void PrintALLMessages(string sFolder)
        {
            //a FETCH 0:[최대UID|*] (UID RFC822.SIZE FLAGS BODY[HEADER.FIELDS (FROM TO SUBJECT DATE MESSAGE-ID)])
            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED, e.Message);
                }

            }
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, "INBOX");
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

            ArrayList asResultArray = new ArrayList();
            string sCommand="";// = IMAP_SELECT_COMMAND + sFolder + IMAP_COMMAND_EOL; 
            sCommand+= "UID "+IMAP_FETCH_COMMAND;
            sCommand += " " + " 0:5 (BODY[HEADER.FIELDS (Subject)])" + IMAP_COMMAND_EOL;
            //sCommand += " 0:* (BODY[HEADER.FIELDS (X-MMS-MESSAGE-ID)])";

            
            //IMAP_COMMAND_EOL 을 꼭 넣어줘야 명령어가 제대로 들어간다.

            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                //if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                //{

                //    foreach (string FolderName in asResultArray)
                //    {
                //        Console.WriteLine(FolderName);
                //    }
                //}
                //else throw e_select;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// IMAP 서버에 존재하는 모든 폴더 이름을 출력합니다.
        /// </summary>
        public void PrintALLFolders()
        {
            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED, e.Message);
                }

            }
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, "INBOX");
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

            ArrayList asResultArray = new ArrayList();

            //LIST "" "*"* LIST <\HasNoChildren> "/" Backup

            string sCommand = "LIST \"\"  \"*\"" + IMAP_COMMAND_EOL;
            
            try
            {
                eImapResponse = SendAndReceiveForUTF8(sCommand, ref asResultArray);
                //if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                //{

                //    foreach (string FolderName in asResultArray)
                //    {
                //        Console.WriteLine(FolderName);
                //    }
                //}
                //else throw e_select;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 문자열을 QuotedPrintable 포맷으로 인코딩합니다.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string EncodeQuotedPrintable(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            StringBuilder builder = new StringBuilder();

            byte[] bytes = Encoding.UTF8.GetBytes(value);
            foreach (byte v in bytes)
            {
                // The following are not required to be encoded:
                // - Tab (ASCII 9)
                // - Space (ASCII 32)
                // - Characters 33 to 126, except for the equal sign (61).

                if ((v == 9) || ((v >= 32) && (v <= 60)) || ((v >= 62) && (v <= 126)))
                {
                    builder.Append(Convert.ToChar(v));
                }
                else
                {
                    builder.Append('=');
                    builder.Append(v.ToString("X2"));
                }
            }

            char lastChar = builder[builder.Length - 1];
            if (char.IsWhiteSpace(lastChar))
            {
                builder.Remove(builder.Length - 1, 1);
                builder.Append('=');
                builder.Append(((int)lastChar).ToString("X2"));
            }

            return builder.ToString();
            //=?utf-8?Q?=EC=95=88=EB=85=95?=
        }
        /// <summary>
        /// 보통 MIME형식의 메일은 영어만 제대로 출력하고 한글(UTF-8형식)은 지원하지 않습니다.
        /// 한글 문자열을 메일 헤더에 맞게 인코딩합니다.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string EncodeQuotedPrintableForHeader(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            StringBuilder builder = new StringBuilder();

            byte[] bytes = Encoding.UTF8.GetBytes(value);
            foreach (byte v in bytes)
            {
                // The following are not required to be encoded:
                // - Tab (ASCII 9)
                // - Space (ASCII 32)
                // - Characters 33 to 126, except for the equal sign (61).

                if ((v == 9) || ((v >= 32) && (v <= 60)) || ((v >= 62) && (v <= 126)))
                {
                    builder.Append(Convert.ToChar(v));
                }
                else
                {
                    builder.Append('=');
                    builder.Append(v.ToString("X2"));
                }
            }

            char lastChar = builder[builder.Length - 1];
            if (char.IsWhiteSpace(lastChar))
            {
                builder.Remove(builder.Length - 1, 1);
                builder.Append('=');
                builder.Append(((int)lastChar).ToString("X2"));
            }
            string ForM= "=?utf-8?Q?"+ builder.ToString()+"?=";
            return ForM;
            //=?utf-8?Q?=EC=95=88=EB=85=95?=
        }
        /// <summary>
        /// 문자열을 정해진 길이만큼 일정하게 나눠줍니다.
        /// </summary>
        /// <param name="str">대상 문자열</param>
        /// <param name="len">분할할 길이단위</param>
        /// <returns></returns>
       public string[] CSplit(string str, int len)
        {
            int i, count = (str.Length + len - 1) / len;
           string[] arr = new string[count];

            for (i = 0; i < count - 1; i++)
                arr[i] = str.Substring(i * len, len);

            arr[i] = str.Substring(i * len);
            
            return arr;
        }
        /// <summary>
        /// 문자열을 HTML 태그로 둘러쌓인 형태로 인코딩합니다.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string StringToHTML(string str)
        {
           string HTMLF="<html> <head> <style> p{margin-top:0;margin-bottom:0} </style> </head> <body> <div style=\"color:#111;font-family:Apple SD Gothic Neo, Mgun Gothic,sans-serif;font-size:10pt;line-height:1.5;\"><p><br></p> <p><br></p><p>"+str+"</p></div> </body> </html>";
           string Result = HTMLF.Replace("\r\n","<br>");
           return Result;
        }
        /// <summary>
        /// BASE64 문자열을 문자열로 대코딩 해줍니다.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string DecodeFromBASE64(string str)
        {
            byte[] bytetest = Convert.FromBase64String(str);
            string result = Encoding.UTF8.GetString(bytetest);
            return result;
        }
        /// <summary>
        /// MessageAppend : 지정된 IMAP 서버의 폴더에 MIME 표준 메일 형식의 메세지를 저장합니다. 
        /// <param name="sFolder">Message를 저장할 IMAP 서버의 폴더 이름 입니다. "Sent", "Inbox", "Drafts", "Junks", "Trash" 폴더 대소문자를 주의해주세요.</param>
        /// <param name="msg">465포트 전용 Web Mail Message입니다.</param>
        /// <param name="bCheckTOFROM">수신자와 발신자를 체크하여 "내게쓴편지함"으로 자동전송 여부를 판단합니다.</param>
        /// </summary>
        public void MessageAppend(string sFolder,System.Web.Mail.MailMessage msg,bool bCheckTOFROM)
        {
            //헤더가 한글일때만 EncodedQuotedPrintableForHeader() 메서드를 이용한다.
            //헤더가 영어일때는 그냥 치는게 제대로 출력된다.
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, sFolder);
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
            ArrayList asResultArray = new ArrayList();
            string Command = "";
            //string FilePath = "";

            char[] c =  sFolder.ToCharArray();
            
            
            /////////////////메세지 헤더 본문/////////////////////
            Command += "APPEND " +sFolder+ " {000000}\r\n";
            Command += "Date:" + DateTime.Now.ToString() + "\r\n";
            Command += "To:" + msg.To+"\r\n";//gudtkdml@naver.com\r\n";
            Command += "From:<" + msg.From + ">\r\n";//EncodeQuotedPrintableForHeader("Mailer") + "<Mailersot@daum.net>\r\n";
            Command += "Subject:" + EncodeQuotedPrintableForHeader(msg.Subject) + "\r\n";
            Command += "MIME-Version:1.0\r\n";
            Command += "X-Originating-IP: [" + GetLocalIP() + "]\r\n";
            Command += "X-Mailer: Mailer\r\n";
            Command += "Content-Type:multipart/mixed;boundary=\"MailPart_Boundary\"\r\n\r\n";
            Command += "--MailPart_Boundary\r\n";
            
            //Mail Text Body
            //StringToHTML() 메서드 이용하여 String 에서 HTML로 출력
            //Content-Type이 text/html 이므로 굳이 내용을 인코딩 할 필요 없다.
            Command += "Content-Type:text/html;Charset=utf-8" + "\r\n";
            Command += "Content-Transfer-Encoding: base64"+"\r\n";//0708 문제생기면 바로 삭제
            Command += "\r\n";
            //Command +=  StringToHTML(msg.Body)+"\r\n\r\n";원본 0708 문제생기면 다시 복구
            Command +=  StringToBase64(StringToHTML(msg.Body)) + "\r\n\r\n";//0708 문제생기면 바로 삭제
            Command += "--MailPart_Boundary\r\n";
            int d = Command.Length; //첨부파일 없으면 최소 000
            
            /////////////////////////////////////////첨부파일 로직//////////////////////////////////////////
            IList attachments = msg.Attachments;
            
            string AFileName = ""; //명령어에 들어갈 첨부파일 이름이다.
            char[] separator = @"\".ToCharArray();
            //조건 사용법 bool d = attachments[0].ToString().Contains("xlsx");
            System.Web.Mail.MailAttachment ma;
            for (int i = 0; i < attachments.Count;i++ )
            {
                ma = (System.Web.Mail.MailAttachment)attachments[i];
                
                FileInfo FI = new FileInfo(ma.Filename.ToString());
                string FP = FI.DirectoryName;
                AFileName = FI.Name.ToString();
                string Extension = FI.Extension.ToLower();
                if (Extension == ".xlsx" || Extension == ".xls")
                {
                    //xlsx
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:vnd.openxmlformats-officedocument.spreadsheetml.sheet;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".pdf")
                {
                    //PDF
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:application/pdf;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".txt" || Extension == ".bin")
                {
                    //PDF
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:application/octet-stream;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".pptx" || Extension == ".ppt")
                {
                    //PDF
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:application/vnd.mspowerpoint;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension==".doc")
                {
                    //PDF
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:application/msword;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".jpg" || Extension == ".jpeg")
                {
                    //JPEG
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:image/jpeg; name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".png")
                {
                    //JPEG
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "Content-Type:image/png; name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".zip")
                {

                    ////ZIP
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "Content-Type:application/zip;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".rar")
                {

                    ////ZIP
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "Content-Type:application/x-rar-compressed;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else if (Extension == ".7z")
                {

                    ////ZIP
                    Command += "Content-Transfer-Encoding:base64" + "\r\n";
                    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "Content-Type:application/x-7z-compressed;name=\"" + EncodeQuotedPrintableForHeader(AFileName) + "\"" + "\r\n";
                    Command += "\r\n";
                    Command += FileToBase64(ma.Filename.ToString()) + "\r\n";
                    Command += "--MailPart_Boundary\r\n";
                }
                else
                {
                    //오류 출력 메세지: 해당 형식의 첨부파일은 지원하지 않습니다.
                }
            }
            Command += "--MailPart_Boundary--" + "\r\n\r\n";

            //수신자와 발신자가 같을 경우 "내게쓴편지함"으로 전송하는 로직
            int m;
            string sCommand = "";
            if(msg.To==msg.From)
            {
                if (bCheckTOFROM)
                {
                    if(msg.From.Contains("daum.net")||msg.From.Contains("paran.com.")||msg.From.Contains("hanmail.net"))
                    {
                        m = Encoding.ASCII.GetByteCount(Command.Replace("APPEND " + sFolder + " {000000}\r\n", "")) - 1;
                        //&sLSsjMT007jJwNVo- 같은 문자는 UTF-16, 즉 유니코드이다. 이건 command를 ascii 코드로 변환해서
                        //보내면 알아듣는다.
                        sCommand += Command.Replace(sFolder, "&sLSsjMT007jJwNVo-").Replace("{000000}", "{" + m.ToString() + "}");
                    }
                    else if(msg.From.Contains("kakao.com"))
                    {
                        m = Encoding.ASCII.GetByteCount(Command.Replace("APPEND " + sFolder + " {000000}\r\n", "")) - 1;
                        sCommand += Command.Replace(sFolder, "&sLSsjMT0ulTHfNVo-").Replace("{000000}", "{" + m.ToString() + "}");
                    }
                }
                else
                {
                    m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND " + sFolder + " {000000}\r\n", "")) - 1;
                    sCommand += Command.Replace("{000000}", "{" + m.ToString() + "}");
                }
            }
            //그게 아니라면 원하는 폴더로 들어간다.
            else
            {
                m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND " + sFolder + " {000000}\r\n", "")) - 1;
                sCommand += Command.Replace("{000000}", "{" + m.ToString() + "}");
            }
            
            
            //////////////////////////////////////////////////////

            //string sCommand = Command.Replace("{000000}", "{" + m.ToString() + "}");
            try
            {
                if(msg.To==msg.From)
                {
                   if(bCheckTOFROM)
                   {
                        eImapResponse = SendAndReceive(sCommand,ref asResultArray);
                   }
                    else
                   {
                        eImapResponse = SendAndReceiveForUTF8(sCommand, ref asResultArray);
                   }
                }
                else
                {
                    eImapResponse = SendAndReceiveForUTF8(sCommand, ref asResultArray);
                }
                
                

                if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {

                    foreach (string ss in asResultArray)
                    {
                        // Console.WriteLine(s);
                    }
                }
                else throw e_select;
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(e.Message);
            }
        }
        /// <summary>
        /// 지정된 IMAP 서버의 폴더에 MIME 표준 메일 형식의 메세지를 저장합니다. 
        /// 이 메서드는 테스트용으로 사용합니다.
        /// </summary>
        //public void MessageAppend()
        //{
        //    ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
        //    ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, "Sent");
        //    ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

        //    ArrayList asResultArray = new ArrayList();

        //    // 왜 자꾸 이름 없는 첨부파일 생기는거지? -> {} 속 옥텟 수(메일의 char 기준) 제대로 정확히뽑아줘야 한다.
        //    //US_ASCII
            
        //    //string Command = "APPEND Sent (" + s + "Seen) {000}" + "\r\n";//230
        //    ////Command += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    ////Command += "FROM:" +EncodeQuotedPrintableForHeader("Mailer")+ "<Mailer@daum.net>" + "\r\n";
        //    ////Command += "SUBJECT:" + "Test" + "\r\n";
        //    ////Command += "TO:gudtkdml@naver.com" + "\r\n";
        //    ////Command += "MIME-Version:1.0" + "\r\n";
        //    //////Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //    ////Command += "Content-Type:text/plain; charset:US-ASCII" + "\r\n\r\n";
        //    ////Command += "VV" + "\r\n";
        //    //Command += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    //Command += "FROM:" + EncodeQuotedPrintableForHeader("Mailer") + "<Mailer@daum.net>" + "\r\n";
        //    //Command += "SUBJECT:" + EncodeQuotedPrintableForHeader(DateTime.Now.ToString()+" 테스트") + "\r\n";
        //    //Command += "TO:gudtkdml@naver.com" + "\r\n";
        //    //Command += "Content-Type:multipart/mixed;" + "\r\n";
        //    //Command += "MIME-version:1.0" + "\r\n";
        //    //Command += "boundary=\"XXXXboundary text\"" + "\r\n";
        //    //Command += "\r\n";
        //    //Command += "XXXXboundary text" + "\r\n";
        //    //Command += "Content-Type: message/rfc822" + "\r\n";
        //    //Command += "MIME-version:1.0" + "\r\n";
        //    //Command += "Content-Transfer-Encoding:7bit" + "\r\n";
        //    //Command += "\r\n";
        //    //Command += "Test" + "\r\n";
        //    //Command += "XXXXboundary text" + "\r\n";
        //    //Command += "MIME-version:1.0" + "\r\n";
        //    //Command += "Content-Type: text/html; charset=utf-8" + "\r\n";
        //    //Command += "Content-Transfer-Encoding:quoted-printable+" + "\r\n";
        //    //Command += "\r\n";
        //    //Command += "<b>Hello world!</b>" + "\r\n";
        //    //Command += "XXXXboundary text" + "\r\n";
        //    //Command += "MIME-version:1.0" + "\r\n";
        //    //Command += "Content-Type: text/plain; charset=us-ascii" + "\r\n";
        //    //Command += "\r\n";
        //    //Command += "HH" + "\r\n";
        //    //Command += "XXXXboundary text" + "\r\n";
        //    //Console.WriteLine("///////////////////////////////////////");
        //    //////////////////////그나마 제일 정확한 옥텟 계산인것 같다. +1 해야 완전 출력
        //    //char[] d = Command.Replace("\r\n", "").Replace("APPEND Sent", "").Replace("{000}", "").ToCharArray();//.Remove(0, 29).
        //    ///////////////////////////////

        //    //int l = Command.Replace("\r\n", "").Replace("APPEND Sent", "").Replace("{000}", "").ToCharArray().Length;
        //    //int ds = Encoding.UTF8.GetByteCount(d);

        //    //string g = Command.Replace("\r\n", "").Remove(0, 27);
        //    //int os = Encoding.UTF8.GetByteCount(Command.Remove(0, 29));
        //    //int oi = Encoding.ASCII.GetByteCount(d);

        //    ////"{" number "}" CRLF *CHAR8; Number represents the number of CHAR8s
        //    //string sCommand = "APPEND Sent (" + s + "Seen) {" + l + "}" + "\r\n";//186이 전체가 나오는 옥텟이다..
        //    //sCommand += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    //sCommand += "FROM:" + EncodeQuotedPrintableForHeader("Mailer") + "<Mailer@daum.net>" + "\r\n";
        //    //sCommand += "SUBJECT:" + EncodeQuotedPrintableForHeader(DateTime.Now.ToString() + " 테스트") + "\r\n";
        //    //sCommand += "TO:gudtkdml@naver.com" + "\r\n";
        //    //sCommand += "Content-Type:multipart/mixed;" + "\r\n";
        //    //sCommand += "MIME-version:1.0" + "\r\n";
        //    //sCommand += "boundary=\"XXXXboundary text\""+"\r\n";
        //    //sCommand += "\r\n";
        //    //sCommand += "XXXXboundary text" + "\r\n";
        //    //sCommand += "Content-Type: message/rfc822"+"\r\n";
        //    //sCommand += "MIME-version:1.0" + "\r\n";
        //    //sCommand += "Content-Transfer-Encoding:utf-8"+"\r\n";
        //    //sCommand += "\r\n";
        //    //sCommand += "Test"+ "\r\n";
        //    //sCommand += "XXXXboundary text" + "\r\n";
        //    //sCommand += "MIME-version:1.0" + "\r\n";
        //    //sCommand += "Content-Type: text/html; charset=utf-8"+"\r\n";
        //    //sCommand += "Content-Transfer-Encoding:quoted-printable+" + "\r\n";
        //    //sCommand += "\r\n";
        //    //sCommand += "<b>Hello world!</b>"+"\r\n";
        //    //sCommand += "XXXXboundary text" + "\r\n";
        //    //sCommand += "MIME-version:1.0" + "\r\n";
        //    //sCommand += "Content-Type: text/plain; charset=us-ascii" + "\r\n";
        //    //sCommand += "\r\n";
        //    //sCommand += "HH" + "\r\n";
        //    //sCommand += "XXXXboundary text" + "\r\n";
        //    //전송 데이타의 type/subtype[우편물 유형]과 character-set[사용된 문자세트]을 표시함.
            
        //    //sCommand += "Content-Transfer-Encoding:base64" + "\r\n"; //문제시 삭제할 것
        //    //전송 데이타의 body를 인코딩한 방법[인코딩 방식]을 표시함. 
        //    //  Base64와 Quoted-Printable 방식은 8bit코드를 7bit코드로 인코딩하고, 다시 7bit를 8bit로
        //    //  디코딩합니다. 그러므로 HTML문서를 전자메일로(SMTP로) 보낼 때나, 그래픽 파일을 첨부파일로 보낼
        //    //  때에 이들 문서들은 7bit 텍스트(문자 메시지) 이외에 8bit 이미지 등을 포함하고 있으므로 Base64와
        //    //  Quoted-Printable 방식 중에 하나를 사용해야 합니다. 실제로 Outlook Express는 이 두가지 중 하나로
        //    //  설정되어 있음을 확인할 수 있습니다.
            
            
        //    //2022-06-13 본문을 ISO-2022-KR 로 인코딩 하는것 같다.
        //    //본문 한글로 출력하는 법 연구해보자... 그 다음은 첨부파일..시바
           
        //    //          Content-Type: multipart/mixed;
        //    //        boundary="XXXXboundary text"

        //    //This is a multipart message in MIME format.

        //    //--XXXXboundary text
        //    //Content-Type: text/plain

        //    //this is the body text

        //    //--XXXXboundary text
        //    //Content-Type: text/plain;
        //    //Content-Disposition: attachment;
        //    //        filename="test.txt"

        //    //this is the attachment text

        //    //--XXXXboundary text--
        //    //string sCommand = "APPEND Sent (" + s + "Seen) {232}\r\n";
        //    //sCommand += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    //sCommand += "FROM:<Mailer@daum.net>\r\n";
        //    //sCommand += "SUBJECT:afternoon meeting\r\n";
        //    //sCommand += "TO:gudtkdml@naver.com\r\n";
        //    //sCommand += "MIME-Version: 1.0\r\n";
        //    //sCommand += "Content-Type:text/plain;CHARSET=utf-8" + "\r\n\r\n";//us-ascii
        //    //sCommand += "Hello Joe, do you think we can meet at 3:30 tomorrow?\r\n";
        //    //sCommand += EUCKR_TO_UTF8("시발")+"\r\n";
            
        //    //테스트 명령어를 위한 변수
        //    //테스트 메일 작성 할땐 true 로 변경해 줄것
        //    bool bTesting = false;
        //    string Command = "";
        //    string sCommand="";
        //    ////////////////////////////////////////////테스트 양식////////////////////////////////////////
        //    /////////////////////////////////////////Start-Line////////////////////////////////////////////
        //    ////////////////////////////////////////////날짜////////////////////////////////////////
        //    //bTesting = true;
        //    ////코딩 start-line

        //    ////코딩 end-line
        //    //Command = null;
        //    //sCommand = null;
        //    //bTesting = false;
        //    /////////////////////////////////////////End//-Line////////////////////////////////////////////
        //    ///////////////////////////////////////////////////////////////////////////////////////////////
        //    //////////////////////////////2022-06-15 지금까진 가장 완벽한 Command/////////////////////////
        //    /////////////////////////////////테스트 중이 아니면 기본 명령어로 사용한다.///////////////////
            
        //    string DefaultCommand = "APPEND Sent {232}\r\n";
        //    DefaultCommand += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    DefaultCommand += "FROM:" + "Mailer<Mailer@daum.net>\r\n";
        //    DefaultCommand += "SUBJECT:" + DateTime.Now.ToString() + "테스트" + "\r\n";
        //    DefaultCommand += "TO:gudtkdml@naver.com\r\n";
        //    DefaultCommand += "MIME-Version: 1.0\r\n";
        //    DefaultCommand += "Content-Type:text/html;CHARSET=utf-8" + "\r\n\r\n";//us-ascii
        //    DefaultCommand += "안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 " + "\r\n";
        //    int Defaultm = Encoding.UTF8.GetByteCount(DefaultCommand.Replace("APPEND Sent {232}\r\n", "")) - 1;

        //    string DefaultsCommand = "APPEND Sent {" + Defaultm + "}\r\n";
        //    DefaultsCommand += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    DefaultsCommand += "FROM:" + "Mailer<Mailer@daum.net>\r\n";
        //    DefaultsCommand += "SUBJECT:" + DateTime.Now.ToString() + "테스트" + "\r\n";
        //    DefaultsCommand += "TO:gudtkdml@naver.com\r\n";
        //    DefaultsCommand += "MIME-Version: 1.0\r\n";
        //    DefaultsCommand += "Content-Type:text/html;CHARSET=utf-8" + "\r\n\r\n";//us-ascii
        //    DefaultsCommand += "안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 안녕하세요 " + "\r\n";
        //    //////////////////////////////2022-06-15 지금까진 가장 완벽한 Command/////////////////////////
        //    //////////////////////////////////////////////////////////////////////////////////////////////
        //    ////////////////////2022-06-15////////////////////////////////////////////////////////////////
        //    //////////////////text/html 타입 테스트///////////////////////////////////////////////////////
        //    bTesting = true;
        //    Command = "APPEND Sent {000}\r\n";
        //    Command += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    Command += "FROM:" + "Mailer<Mailer@daum.net>\r\n";
        //    Command += "SUBJECT:" + DateTime.Now.ToString() + "테스트" + "\r\n";
        //    Command += "TO:gudtkdml@naver.com\r\n";
        //    Command += "MIME-Version:1.0\r\n";
        //    Command += "Content-Type:text/html;CHARSET=utf-8"+"\r\n\r\n";
        //    //Command += "Content-Transfer-Encoding:base64\r\n\r\n";
        //    //Command += "<html> <head> <style> p{margin-top:0;margin-bottom:0} </style> </head> <body> <div style=\"color:#111;font-family:Apple SD Gothic Neo,Malgun Gothic,'아케이',sans-serif;font-size:10pt;line-height:1.5;\"><p><br></p> <p> 테스트 </p> <p> <br></p></div> </body> </html>\r\n";
        //    Command += "테스트\r\n";
        //    int m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND Sent {000}\r\n", "")) - 1;
        //    sCommand = "APPEND Sent {"+m+"}\r\n";
        //    sCommand += "DATE:" + DateTime.Now.ToString() + "\r\n";
        //    sCommand += "FROM:" + "Mailer<Mailer@daum.net>\r\n";
        //    sCommand += "SUBJECT:" + DateTime.Now.ToString() + "테스트" + "\r\n";
        //    sCommand += "TO:gudtkdml@naver.com\r\n";
        //    sCommand += "MIME-Version:1.0\r\n";
        //    sCommand += "Content-Type:text/html;CHARSET=utf-8"+"\r\n\r\n";
        //    //Command += "Content-Transfer-Encoding:base64\r\n\r\n";
        //    //sCommand += "<html> <head> <style> p{margin-top:0;margin-bottom:0} </style> </head> <body> <div style=\"color:#111;font-family:Apple SD Gothic Neo,Malgun Gothic,'아케이',sans-serif;font-size:10pt;line-height:1.5;\"><p><br></p> <p> 테스트 </p> <p> <br></p></div> </body> </html>\r\n";
        //    sCommand += "테스트\r\n";
        //    ///////////전송 완료  Content-Transfer-Encoding:base64 는 첨부파일 아니면 사용하지 않는게 좋다.
        //    //추가하고 이거 전송하면 글자가 다 깨져서 나온다. APPEND 기능 만악의 근원.....
        //    Command = null;
        //    sCommand = null;
        //    bTesting = false;
        //    //////////////////////////////////////////////초기화 세팅/////////////////////////////////////
        //   // Command = null;
        //   // sCommand = null;
        //   // bTesting = false;
        //   // //////////////////////////////////////////////////////////////////////////////////////////////
        //   // /////////////////////////////////////////Start-Line////////////////////////////////////////////
        //    bTesting = true;
        //    ////코딩 start-line
        //    Command += "APPEND Sent {000}\r\n";
        //    Command += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    Command += "To: gudtkdml@naver.com\r\n";
        //    Command += "From:Mailer<Mailersot@daum.net>\r\n";
        //    Command += "Subject:" + DateTime.Now.ToString() + " 테스트\r\n";
        //    Command += "MIME-Version:1.0\r\n";
        //    Command += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    Command += "Content-Type:text/html;Charset=utf-8"+"\r\n\r\n";
        //    // Command += "Content-Trasnsfer-Encoding:8bit\r\n\r\n";
        //    Command += "테스트\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    //Command += "Content-Type: image/jpgeg;name=\"logo.png\"\r\n";
        //    //Command += "Content-Transfer-Encoding: base64";
        //    //Command += "Content-Disposition: inline;filename\"Test.xml\"\r\n";
        //    //Command += "Test_Boundary\r\n";

        //    m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND Sent {000}\r\n", "")) - 1;

        //    sCommand += "APPEND Sent {" + m + "}\r\n";
        //    sCommand += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    sCommand += "To: gudtkdml@naver.com\r\n";
        //    sCommand += "From:Mailer<Mailersot@daum.net>\r\n";
        //    sCommand += "Subject:" + DateTime.Now.ToString() + " 테스트\r\n";
        //    sCommand += "MIME-Version:1.0\r\n";
        //    sCommand += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    sCommand += "Content-Type:text/html;Charset=utf-8"+"\r\n\r\n";
        //    // sCommand += "Content-Trasnsfer-Encoding:8bit\r\n\r\n";
        //    sCommand += "테스트\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    //sCommand += "Content-Type: image/jpgeg;name=\"logo.png\"\r\n";
        //    //sCommand += "Content-Transfer-Encoding: base64";
        //    //sCommand += "Content-Disposition: inline;filename\"Test.xml\"\r\n";
        //    //sCommand += "Test_Boundary\r\n";

        //    Command = null;
        //    sCommand = null;
        //    bTesting = false;
        //   // //너무 늦어서 포기...
        //   //일단 전송 성공.. 바운더리 사용할땐 앞에 반드시 "--"와야 한다.
        //    // 가급적이면 CRLF 랑 string 붙이지 말고 + 할것
        //    //https://www.php.net/manual/en/function.imap-append.php : 참고해서 만들어보자
        //    /////////////////////////////////////////End//-Line////////////////////////////////////////////
        //    ////////////////////2022-06-15////////////////////////////////////////////////////////////////
        //    /////////////////////////////////////////Start-Line////////////////////////////////////////////
        //    ////////////////////////////////////////////2022-06-16////////////////////////////////////////
        //    // 다른 메일은 잘 전송된다.. 이미지는 아직도 깨지지만..
        //    // 엑셀파일 base64로 인코딩해서 보냈더니
        //    //명령줄 읽다가 오류생기고(출력 못하게 해야겠다. log메서드 삭제..)
        //    //결론적으로 BAD 뜬다.
        //    //Maximum Command line exceed.. 검색해보니 sCommand 가 1000자 넘으면 오류생긴다..
        //    bTesting = true;
        //    //string escape = @"\";
        //    ////코딩 start-line
        //    Command += "APPEND Sent {000}\r\n";
        //    Command += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    Command += "To: gudtkdml@naver.com\r\n";
        //    Command += "From:Mailer<Mailersot@daum.net>\r\n";
        //    Command += "Subject:" + DateTime.Now.ToString() + " 테스트\r\n";
        //    Command += "MIME-Version:1.0\r\n";
        //    Command += "X-Originating-IP: [118.220.119.28]";
        //    Command += "X-mailer:MailerMessageManager"+"\r\n";
        //    Command += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    Command += "Content-Type:text/html;Charset=utf-8" + "\r\n\r\n";
        //    Command += "테스트\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    //Command += "Content-Type: message/rfc822; name=\"캡처.jpg\"" + "\r\n";
        //    Command += "Content-Transfer-Encoding: base64"+"\r\n";
        //    Command += "Content-Disposition: attachment; filename=\"Test.txt\"\r\n";
        //    Command += "Content-Type:octet-stream" + "\r\n\r\n";
        //    Command += "7J206rKD7J2AIO2FjOyKpO2KuCDrrLjshJzsnoXri4jri6Qu"+"\r\n";
        //    Command += "--Test_Boundary"+"\r\n";

        //    m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND Sent {000}\r\n", "")) - 1;
        //    //m = Encoding.ASCII.GetByteCount(Command.Replace("APPEND Sent {000}\r\n", ""))-1;
        //    sCommand += "APPEND Sent {" + m + "}\r\n";
        //    sCommand += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    sCommand += "To: gudtkdml@naver.com\r\n";
        //    sCommand += "From:Mailer<Mailersot@daum.net>\r\n";
        //    sCommand += "Subject:" + DateTime.Now.ToString() + " 테스트\r\n";
        //    sCommand += "MIME-Version:1.0\r\n";
        //    sCommand += "X-Originating-IP: [118.220.119.28]";
        //    sCommand += "X-mailer:MailerMessageManager"+"\r\n";
        //    sCommand += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    sCommand += "Content-Type:text/html;Charset=utf-8" + "\r\n\r\n";
        //    sCommand += "테스트\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    sCommand += "Content-Transfer-Encoding: base64" + "\r\n";
        //    sCommand += "Content-Disposition: attachment; filename=\"Test.txt\"\r\n";
        //    sCommand += "Content-Type:octet-stream" + "\r\n\r\n";
        //    sCommand += "7J206rKD7J2AIO2FjOyKpO2KuCDrrLjshJzsnoXri4jri6Qu"+"\r\n";
        //    sCommand += "--Test_Boundary" + "\r\n";
        //    ////코딩 end-line
        //    Command = null;
        //    sCommand = null;
        //    bTesting = false;
        //    // string 일정한 위치마다 \r\n 박는 메서드 만들어 줄것.. 이거 해야maximum command line exceed 오류 발생 없이 잘 들어간다.
        //    // 왜 모든 파일이 다 손상되어서 가는거지???
        //    // ascii 로 해도 손상됨
        //    // Text 보내보니까 base64 인코딩된 문자열 사이에 CRLF 넣어도 이상 없음..
        //    // 실제 파일 크기랑 첨부파일로 달린 크기를 보니 다르다..
        //    // 제대로 나오는 애들은 둘 다 크기가 같다.
        //    // 인코딩에 문제가 있는것인지 디코딩이 문제인건지 알아봐야 한다.
        //    /////////////////////////////////////////End//-Line////////////////////////////////////////////
        //  ////////옥텟 계산을 어떻게 해야하는거지
        //    //성공
        //    /////////////////////////////////////////Start-Line////////////////////////////////////////////
        //    ////////////////////////////////////////////날짜////////////////////////////////////////
            
        //    bTesting = true;
        //    ////코딩 start-line
        //   // escape = @"\";
        //   // ////코딩 start-line
        //   // string result = "";
        //   // byte[] converted = FileToByte(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\통합 문서1.xlsx");
        //   // //foreach (byte CCC in converted)
        //   // //{
        //   // //    result += CCC;
        //   // //}
        //   // result += Convert.ToBase64String(converted);
        //   // string c = result;
        //   // int uc =c.Length; byte[] cb = Encoding.UTF8.GetBytes(c.ToCharArray());
        //   // string forc = "";
        //   // foreach(string b in CSplit(c,76))
        //   // {
        //   //     forc += b;
        //   // }
            
        //   // //Console.WriteLine(forc);
        //   // Command += "APPEND Sent {00000}\r\n";
        //   // Command += "Date:" + DateTime.Now.ToString() + "\r\n";
        //   // Command += "To: gudtkdml@naver.com\r\n";
        //   // Command += "From:" + EncodeQuotedPrintableForHeader("Mailer") + "<Mailersot@daum.net>\r\n";
        //   // Command += "Subject:" +EncodeQuotedPrintableForHeader( DateTime.Now.ToString()) + " " + EncodeQuotedPrintableForHeader("Mailer") + "\r\n";
        //   // Command += "MIME-Version:1.0\r\n";
        //   // Command += "X-Originating-IP: ["+GetLocalIP()+"]\r\n";
        //   // Command += "X-Mailer: Mailer\r\n";
        //   // Command += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //   // Command += "--Test_Boundary\r\n";
        //   // Command += "Content-Transfer-Encoding:base64";
        //   // Command += "Content-Type:text/html;Charset=utf-8" + "\r\n";
        //   // Command += "\r\n";
        //   // Command += "PGh0bWw+CjxoZWFkPgogICAgPHN0eWxlPgogICAgICAgIHB7bWFyZ2luLXRvcDowO21hcmdpbi1ib3R0b206MH0KICAgIDwvc3R5bGU+CjwvaGVhZD4KPGJvZHk+CiAgICA8ZGl2IHN0eWxlPSJjb2xvcjojMTExO2ZvbnQtZmFtaWx5OkFwcGxlIFNEIEdvdGhpYyBOZW8sTWFsZ3VuIEdvdGhpYywn66eR7J2AIOqzoOuUlScsc2Fucy1zZXJpZjtmb250LXNpemU6MTBwdDtsaW5lLWhlaWdodDoxLjU7Ij48cD48YnI+PC9wPgo8cD48YnI+PC9wPgo8cD7snbTqsoPsnYAg7YWM7Iqk7Yq47J6F64uI64ukLiDssqjrtoDtjIzsnbzsnYQg7LKo67aA7ZWp64uI64ukLjwvcD48L2Rpdj4KPC9ib2R5Pgo8L2h0bWw+Cg==\r\n\r\n";
        //   // Command += "--Test_Boundary\r\n";
        //   // //Command += "Content-Type: message/rfc822; name=\"캡처.jpg\"" + "\r\n";
        //   // Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //   // Command += "Content-Disposition:attachment;filename=\""+EncodeQuotedPrintableForHeader("통합 문서1")+".xlsx\"\r\n";
        //   // Command += "Content-Type:vnd.openxmlformats-officedocument.spreadsheetml.sheet;name=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //   // Command += "\r\n";
        //   // Command += forc + "\r\n";
        //   // Command += "--Test_Boundary--" + "\r\n\r\n";

        //   // m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND Sent {00000}\r\n", "")) - 1;
        //   // //m = Encoding.ASCII.GetByteCount(Command.Replace("APPEND Sent {00000}\r\n", ""))-1;
        //   // sCommand += "APPEND Sent {"+m+"}\r\n";
        //   // sCommand += "Date:" +DateTime.Now.ToString() + "\r\n";
        //   // sCommand += "To:gudtkdml@naver.com\r\n";
        //   // sCommand += "From:"+EncodeQuotedPrintableForHeader("Mailer")+"<Mailersot@daum.net>\r\n";
        //   // sCommand += "Subject:" +EncodeQuotedPrintableForHeader( DateTime.Now.ToString()) + " "+EncodeQuotedPrintableForHeader("Mailer")+"\r\n";
        //   // sCommand += "MIME-Version:1.0\r\n";
        //   // sCommand += "X-Originating-IP: [" + GetLocalIP() + "]\r\n";
        //   // sCommand += "X-Mailer: Mailer\r\n";
        //   // sCommand += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //   // sCommand += "--Test_Boundary\r\n";
        //   // sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //   // sCommand += "Content-Type:text/html;Charset=utf-8" + "\r\n";
        //   // sCommand +=  "\r\n";
        //   // sCommand += "PGh0bWw+CjxoZWFkPgogICAgPHN0eWxlPgogICAgICAgIHB7bWFyZ2luLXRvcDowO21hcmdpbi1ib3R0b206MH0KICAgIDwvc3R5bGU+CjwvaGVhZD4KPGJvZHk+CiAgICA8ZGl2IHN0eWxlPSJjb2xvcjojMTExO2ZvbnQtZmFtaWx5OkFwcGxlIFNEIEdvdGhpYyBOZW8sTWFsZ3VuIEdvdGhpYywn66eR7J2AIOqzoOuUlScsc2Fucy1zZXJpZjtmb250LXNpemU6MTBwdDtsaW5lLWhlaWdodDoxLjU7Ij48cD48YnI+PC9wPgo8cD48YnI+PC9wPgo8cD7snbTqsoPsnYAg7YWM7Iqk7Yq47J6F64uI64ukLiDssqjrtoDtjIzsnbzsnYQg7LKo67aA7ZWp64uI64ukLjwvcD48L2Rpdj4KPC9ib2R5Pgo8L2h0bWw+Cg==\r\n\r\n";
        //   // sCommand += "--Test_Boundary\r\n";
        //   // sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //   // sCommand += "Content-Disposition:attachment;filename=\""+EncodeQuotedPrintableForHeader("통합 문서1")+".xlsx\"\r\n";
        //   // sCommand += "Content-Type:vnd.openxmlformats-officedocument.spreadsheetml.sheet;name=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //   // sCommand += "\r\n";
        //   // sCommand += forc + "\r\n";
        //   // //foreach (string bstr in Split(c, 76))
        //   // //{
        //   // //    sCommand += bstr;
        //   // //}
        //   // //sCommand += "\r\n";
        //   //// sCommand += "7J206rKD7J2AIO2FjOyKpO2KuCDrrLjshJzsnoXri4jri6Qu" + "\r\n";
        //   // sCommand += "--Test_Boundary--" + "\r\n\r\n";
        //    ////코딩 end-line
        //    Command = null;
        //    sCommand = null;
        //    bTesting = false;
        //    //APPEND 명령은 확실히 잘된다. 그런데 첨부파일이 자꾸 깨진다... 왜 그럴까..
        //    //똑같은 파일을 똑같은 제목 내용으로 보내봤다.
        //    //APPEND 된 데이터랑 차이가 좀 크다.
        //    //1. Base64로 인코딩 된 7bit 문자열들이 내용이 다르다.
        //    //2. 다음메일에서 바로 전송한건 원본 파일의 크기와 전송파일의 크기가 같다.(8.66kb)
        //    //   그런데 APPEND 명령어로 넣은건 원본 파일의 크기와 전송파일의 크기가 다르다.(8.66kb VS 10kb)
        //    //   APPEND 가 잘 되는 것을 보면 문법에는 문제 없다. 따라서 첨부파일이 깨지는 이유를 다음과
        //    //   같이 추측할 수 있다.
        //    //   2.1. 인코딩 문제
        //    //   2.2. Fetch 해서 다음메일로 보낸 메세지와 APPEND 한 메세지의 옥탯수, 인코딩 차이를 구별해볼것.
        //    //        그냥 내가 Base64 인코더를 만들어서 시험해볼까
        //    //        http://kimstar.kr/3231/
        //    /////////////////////////////////////////End//-Line////////////////////////////////////////////
        //    /////////////////////////////////////////Start-Line////////////////////////////////////////////
        //    ////////////////////////////////////////////날짜////////////////////////////////////////
        //    bTesting = true;
        //    ////코딩 start-line
        //    escape = @"\";
        //    ////코딩 start-line
           

        //    //Console.WriteLine(forc);
        //    Command += "APPEND Sent {000000}\r\n";
        //    Command += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    Command += "To: gudtkdml@naver.com\r\n";
        //    Command += "From:" + EncodeQuotedPrintableForHeader("Mailer") + "<Mailersot@daum.net>\r\n";
        //    Command += "Subject:" + EncodeQuotedPrintableForHeader(DateTime.Now.ToString()) + " " + EncodeQuotedPrintableForHeader("Mailer") + "\r\n";
        //    Command += "MIME-Version:1.0\r\n";
        //    Command += "X-Originating-IP: [" + GetLocalIP() + "]\r\n";
        //    Command += "X-Mailer: Mailer\r\n";
        //    Command += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    Command += "Content-Transfer-Encoding:base64";
        //    Command += "Content-Type:text/html;Charset=utf-8" + "\r\n";
        //    Command += "\r\n";
        //    Command += "PGh0bWw+CjxoZWFkPgogICAgPHN0eWxlPgogICAgICAgIHB7bWFyZ2luLXRvcDowO21hcmdpbi1ib3R0b206MH0KICAgIDwvc3R5bGU+CjwvaGVhZD4KPGJvZHk+CiAgICA8ZGl2IHN0eWxlPSJjb2xvcjojMTExO2ZvbnQtZmFtaWx5OkFwcGxlIFNEIEdvdGhpYyBOZW8sTWFsZ3VuIEdvdGhpYywn66eR7J2AIOqzoOuUlScsc2Fucy1zZXJpZjtmb250LXNpemU6MTBwdDtsaW5lLWhlaWdodDoxLjU7Ij48cD48YnI+PC9wPgo8cD48YnI+PC9wPgo8cD7snbTqsoPsnYAg7YWM7Iqk7Yq47J6F64uI64ukLiDssqjrtoDtjIzsnbzsnYQg7LKo67aA7ZWp64uI64ukLjwvcD48L2Rpdj4KPC9ib2R5Pgo8L2h0bWw+Cg==\r\n\r\n";
        //    Command += "--Test_Boundary\r\n";

        //    //Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //    //Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //    //Command += "Content-Type:vnd.openxmlformats-officedocument.spreadsheetml.sheet;name=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //    //Command += "\r\n";
        //    //Command += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\통합 문서1.xlsx") + "\r\n";
        //    //Command += "--Test_Boundary\r\n";
        //    //PDF
        //    Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    Command += "Content-Type:application/pdf;name=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    Command += "\r\n";
        //    Command += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\한 장짜리 사용 설명서.pdf") + "\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    //JPEG
        //    Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //    Command += "Content-Disposition:attachment;\r\n";//filename=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    Command += "Content-Type:image/jpeg\r\n";//;name=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    Command += "\r\n";
        //    Command += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\캡처.JPG") + "\r\n";
        //    Command += "--Test_Boundary\r\n";
        //    ////ZIP
        //    Command += "Content-Transfer-Encoding:base64" + "\r\n";
        //    Command += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("엑셀예제") + ".zip\""+"\r\n";
        //    Command += "Content-Type:application/zip;name=\"" + EncodeQuotedPrintableForHeader("엑셀예제") + ".zip\""+"\r\n";
        //    Command += "\r\n";
        //    Command += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\엑셀예제.zip") + "\r\n";

        //    //TXT

        //    //멀티메일

        //    Command += "--Test_Boundary--" + "\r\n\r\n";
        //    m = Encoding.UTF8.GetByteCount(Command.Replace("APPEND Sent {000000}\r\n", "")) - 1;
        //    //m = Encoding.ASCII.GetByteCount(Command.Replace("APPEND Sent {00000}\r\n", ""))-1;
        //    sCommand += "APPEND Sent {" + m + "}\r\n";
        //    sCommand += "Date:" + DateTime.Now.ToString() + "\r\n";
        //    sCommand += "To:gudtkdml@naver.com\r\n";
        //    sCommand += "From:" + EncodeQuotedPrintableForHeader("Mailer") + "<Mailersot@daum.net>\r\n";
        //    sCommand += "Subject:" + EncodeQuotedPrintableForHeader(DateTime.Now.ToString()) + " " + EncodeQuotedPrintableForHeader("Mailer") + "\r\n";
        //    sCommand += "MIME-Version:1.0\r\n";
        //    sCommand += "X-Originating-IP: [" + GetLocalIP() + "]\r\n";
        //    sCommand += "X-Mailer: Mailer\r\n";
        //    sCommand += "Content-Type:multipart/mixed;boundary=\"Test_Boundary\"\r\n\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    //Text
        //    sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //    sCommand += "Content-Type:text/html;Charset=utf-8" + "\r\n";
        //    sCommand += "\r\n";
        //    sCommand += "PGh0bWw+CjxoZWFkPgogICAgPHN0eWxlPgogICAgICAgIHB7bWFyZ2luLXRvcDowO21hcmdpbi1ib3R0b206MH0KICAgIDwvc3R5bGU+CjwvaGVhZD4KPGJvZHk+CiAgICA8ZGl2IHN0eWxlPSJjb2xvcjojMTExO2ZvbnQtZmFtaWx5OkFwcGxlIFNEIEdvdGhpYyBOZW8sTWFsZ3VuIEdvdGhpYywn66eR7J2AIOqzoOuUlScsc2Fucy1zZXJpZjtmb250LXNpemU6MTBwdDtsaW5lLWhlaWdodDoxLjU7Ij48cD48YnI+PC9wPgo8cD48YnI+PC9wPgo8cD7snbTqsoPsnYAg7YWM7Iqk7Yq47J6F64uI64ukLiDssqjrtoDtjIzsnbzsnYQg7LKo67aA7ZWp64uI64ukLjwvcD48L2Rpdj4KPC9ib2R5Pgo8L2h0bWw+Cg==\r\n\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    //xlsx
        //    //sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //    //sCommand += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //    //sCommand += "Content-Type:vnd.openxmlformats-officedocument.spreadsheetml.sheet;name=\"" + EncodeQuotedPrintableForHeader("통합 문서1") + ".xlsx\"\r\n";
        //    //sCommand += "\r\n";
        //    //sCommand += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\통합 문서1.xlsx") + "\r\n";
        //    //sCommand += "--Test_Boundary\r\n";
        //    //PDF
        //    sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //    sCommand += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    sCommand += "Content-Type:application/pdf;name=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    sCommand += "\r\n";
        //    sCommand += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\한 장짜리 사용 설명서.pdf") + "\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    //JPEG
        //    sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //    sCommand += "Content-Disposition:attachment;\r\n";//filename=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    sCommand += "Content-Type:image/jpeg\r\n";//;name=\"" + EncodeQuotedPrintableForHeader("한 장짜리 사용 설명서") + ".pdf\"\r\n";
        //    sCommand += "\r\n";
        //    sCommand += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\캡처.JPG") + "\r\n";
        //    sCommand += "--Test_Boundary\r\n";
        //    ////ZIP
        //    sCommand += "Content-Transfer-Encoding:base64" + "\r\n";
        //    sCommand += "Content-Disposition:attachment;filename=\"" + EncodeQuotedPrintableForHeader("엑셀예제") + ".zip\"\r\n";
        //    sCommand += "Content-Type:application/zip;name=\"" + EncodeQuotedPrintableForHeader("엑셀예제") + ".zip\"\r\n";
        //    sCommand += "\r\n";
        //    sCommand += FileToBase64(@"C:\Users\김이정\Desktop\Mailer Projects\테스트자료\엑셀예제.zip") + "\r\n";
            
        //    ////TXT

        //    //멀티메일

        //    sCommand += "--Test_Boundary--" + "\r\n\r\n";

            
        //    string[] CMD = CSplit(sCommand,78);
        //    //foreach (string cmd in CSplit(sCommand, 78))
        //    //{
        //    //    CMD += cmd;
        //    //}
        //   // Console.WriteLine(CMD);
        //    ////코딩 end-line
        //    //Command = null;
        //    //sCommand = null;
        //    //bTesting = false;
        //    /////////////////////////////////////////End//-Line////////////////////////////////////////////
        //    ///////////////////////////////////////////////////////////////////////////////////////////////
        //    /*MIME 표준 헤더
        //     Content-Type:   text	    텍스트를 포함하는 모든 문서를 나타내며 이론상으로는 인간이 읽을 수 있어야 합니다	text/plain, text/html(다음 메일에서는 기존형이다.), text/css, text/javascript
        //                    image	    모든 종류의 이미지를 나타냅니다. (animated gif처럼) 애니메이션되는 이미지가 이미지 타입에 포함되긴 하지만, 비디오는 포함되지 않습니다.	image/gif, image/png, image/jpeg, image/bmp, image/webp
        //                    audio	    모든 종류의 오디오 파일들을 나타냅니다.	audio/midi, audio/mpeg, audio/webm, audio/ogg, audio/wav
        //                    video	    모든 종류의 비디오 파일들을 나타냅니다.	video/webm, video/ogg
        //                    application	모든 종류의 이진 데이터를 나타냅니다.	application/octet-stream, application/pkcs12, application/vnd.mspowerpoint, application/xhtml+xml, application/xml,  application/pdf, vnd.openxmlformats-officedocument.spreadsheetml.sheet(엑셀)
        //     */

        //    ///////////////////////////////////////////////////////////////////////////////////////////////          
            
        //    try
        //    {
                
        //        if (bTesting == true)//테스트 중이면
        //        {
        //            eImapResponse = SendAndReceiveForUTF8(sCommand, ref asResultArray);
                    
        //        }
        //        else
        //        {
        //            eImapResponse = SendAndReceiveForUTF8(DefaultsCommand, ref asResultArray);
        //        }
        //        if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
        //        {

        //            foreach (string ss in asResultArray)
        //            {
        //                // Console.WriteLine(s);
        //            }
        //        }
        //        else throw e_select;
        //    }
        //    catch (Exception e)
        //    {
        //        System.Windows.Forms.MessageBox.Show(e.Message);
        //    }
        //}
        /// <summary>
        /// 메일을 전송하는 로컬IP를 반환합니다.
        /// </summary>
        /// <returns></returns>
        private string GetLocalIP()
        {
            string myIP = "";
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());

            foreach(IPAddress ip in host.AddressList)
            {
                if(ip.AddressFamily ==AddressFamily.InterNetwork)
                {
                    myIP = ip.ToString();
                    break;
                }
            }
            return myIP;
        }
        /// <summary>
        /// 파일경로에 존재하는 파일을 바이트 단위로 분리하여 BASE64 값으로 인코딩해줍니다.
        /// </summary>
        /// <param name="FilePath"></param>
        /// <returns></returns>
        public string FileToBase64(string FilePath)
        {
            string Result = "";
            if(File.Exists(FilePath))
            {
               ;
                byte[] ConvertedFile = FileToByte(FilePath);
                string Converted = Convert.ToBase64String(ConvertedFile);
                
                foreach (string b in CSplit(Converted, 300))
                {
                    Result += b+"\n";
                }
                
            }
            else
            {
                Console.WriteLine("해당 파일이 경로에 존재하지 않습니다.");
            }
            return Result;
        }
        private string StringToBase64(string str)
        {
            string Result = "";
            byte[] bs = UTF8Encoding.UTF8.GetBytes(str.ToCharArray());
            Result+= Convert.ToBase64String(bs);
            return Result;
        }
        /// <summary>
        /// 파일을 바이트 단위로 쪼개줍니다..
        /// </summary>
        /// <param name="FilePath"></param>
        /// <returns></returns>
        public byte[] FileToByte(string FilePath)
        {
            byte[] Array = null;
            if (File.Exists(FilePath))
            {
                 Array = File.ReadAllBytes(FilePath);
            }
            else
            {
                Console.WriteLine("해당 파일이 경로에 존재하지 않습니다.");
            }
            return Array;
        }
        /// <summary>
        /// UTF-8 인코딩된 문자열을 EUC-KR 로 변경합니다.
        /// </summary>
        /// <param name="strUTF8"></param>
        /// <returns></returns>
        public string UTF8_TO_EUCKR(string strUTF8)
        {

            return Encoding.GetEncoding("euc-kr").GetString(
                Encoding.Convert(
                Encoding.UTF8,
                Encoding.GetEncoding("euc-kr"),
                Encoding.UTF8.GetBytes(strUTF8)));
        }
        /// <summary>
        /// EUC-KR 인코딩된 문자열을 UTF-8 로 변경합니다.
        /// </summary>
        /// <param name="strEUCKR"></param>
        /// <returns></returns>
        public string EUCKR_TO_UTF8(string strEUCKR)
        {
            return Encoding.UTF8.GetString(
                   Encoding.Convert(
                   Encoding.GetEncoding("euc-kr"),
                   Encoding.UTF8,
                   Encoding.GetEncoding("euc-kr").GetBytes(strEUCKR)));
        }
        /// <summary>
        /// 원하는 폴더안에 지정한 갯수 만큼 메세지의 UID 정보를 출력한다.
        /// </summary>
        ///<param name="FolderName"></param>
        /// <param name="startnumber"></param>
        /// <param name="endnumber"></param>
        public void PrintMessageUID(string FolderN,int startnumber,int endnumber)
        {
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            ImapException e_select = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SELECT, FolderN);
            ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);

            ArrayList asResultArray = new ArrayList();
            //string S = "\"("+S+"UnSeen);
            //string sCommand = IMAP_SELECT_COMMAND + "Sent" + IMAP_COMMAND_EOL;
            //sCommand += IMAP_FETCH_COMMAND+ ""+ "2:4 BODY[HEADER.FIELDS]<0.1024>" + IMAP_COMMAND_EOL;
            string sCommand = "FETCH "+startnumber.ToString()+":"+endnumber.ToString()+" (UID)" + IMAP_COMMAND_EOL;

            //sCommand += "Date:" + DateTime.Now.ToString() + IMAP_COMMAND_EOL;

            // sCommand += "Message-Id:<B27397-0100000@Mailer@daum.net>" + IMAP_COMMAND_EOL;

            try
            {
                eImapResponse = SendAndReceiveForUTF8(sCommand, ref asResultArray);
                if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {

                    foreach (string FolderName in asResultArray)
                    {
                        Console.WriteLine(FolderName);
                    }
                }
                else throw e_select;
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(e.Message); ;
            }
        }
/// <summary>
/// 로그인 후 폴더를 선택합니다. 선택된 폴더의 UID 정보, 플래그 등 정보를 출력합니다.
/// </summary>
		public void SelectFolder(string sFolder) 
		{
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(false);
				}
				catch (ImapException e)
				{
					if (e.Type!= ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED,e.Message);	}
				
			}
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			ImapException e_select   = new ImapException (ImapException.ImapErrorEnum.IMAP_ERR_SELECT, sFolder);
			ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			if (sFolder.Length == 0)
			{
				throw e_invalidparam;
			}
			if (m_bIsFolderSelected)
			{
				if (m_sMailboxName == sFolder)
				{
					Log(LogTypeEnum.INFO,"Folder is already selected");
					return ;
				}
				else m_bIsFolderSelected = false;
			}
			ArrayList asResultArray = new ArrayList();
			string sCommand = IMAP_SELECT_COMMAND;
			sCommand += " " + sFolder +IMAP_COMMAND_EOL;
			try
			{
				eImapResponse = SendAndReceive(sCommand, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					m_sMailboxName = sFolder;
					m_bIsFolderSelected = true;
				}
				else throw e_select;
			}
			catch (Exception e)
			{
				throw e;
			}

			//-------------------------
			// PARSE RESPONSE

			bool bResult = false;
			foreach (string sLine in  asResultArray) 
			{
				// If this is an unsolicited response starting with '*'
				if (sLine.IndexOf(IMAP_UNTAGGED_RESPONSE_PREFIX) != -1) 
				{
					// parse the line by space
					string [] asTokens;
					asTokens = sLine.Split(' ');
					if (asTokens[2] == "EXISTS") 
					{
						// The line will look like "* 2 EXISTS"
						m_nTotalMessages = Convert.ToInt32(asTokens[1]);
					}
					else if (asTokens[2] == "RECENT") 
					{
						// The line will look like "* 2 RECENT"
						m_nRecentMessages = Convert.ToInt32(asTokens[1]);
					}
					else if (asTokens[2] == "[UNSEEN") 
					{
						// The line will look like "* OK [UNSEEN 2]"
						string sUIDPart = asTokens[3].Substring(0, asTokens[3].Length-1);
						m_nFirstUnSeenMsgUID = Convert.ToInt32(sUIDPart);
					}
				}
					// If this line looks like "<command-tag> OK ..."
				else if (sLine.IndexOf(IMAP_SERVER_RESPONSE_OK) != -1) 
				{
					bResult = true;
					break;
				}
			}

			if (!bResult) 
				throw e_select;

			string sLogStr = "TotalMessages[" + m_nTotalMessages.ToString() + "] ,";
			sLogStr += "RecentMessages[" + m_nRecentMessages.ToString() + "] ,";
			if (m_nFirstUnSeenMsgUID > 0 )
				sLogStr += "FirstUnSeenMsgUID[" + m_nFirstUnSeenMsgUID.ToString() + "] ,";
			//Log(LogTypeEnum.INFO, sLogStr);

		}

/// <summary>
/// Examine the sFolder/mailbox after login
/// </summary>
/// <param name="sFolder">Mailbox folder</param>
		public void ExamineFolder(string sFolder) 
		{
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(false);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			ImapException e_examine   = new ImapException (ImapException.ImapErrorEnum.IMAP_ERR_EXAMINE, sFolder);
			ImapException e_invalidparam = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			if (sFolder.Length == 0)
			{
				throw e_invalidparam;
			}
			if (m_bIsFolderExamined)
			{
				if (m_sMailboxName == sFolder)
				{
					Log(LogTypeEnum.INFO,"Folder is already selected");
					return;
				}
				else m_bIsFolderExamined = false;
			}
			ArrayList asResultArray = new ArrayList();
			string sCommand = IMAP_EXAMINE_COMMAND;
			sCommand += " " + sFolder +IMAP_COMMAND_EOL;
			try
			{
				eImapResponse = SendAndReceive(sCommand, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					m_sMailboxName = sFolder;
					m_bIsFolderExamined = true;
				}
				else throw e_examine;
			}
			catch (Exception e)
			{
				throw e;
			}
			//-------------------------
			// PARSE RESPONSE

			bool bResult = false;
			foreach (string sLine in  asResultArray) 
			{
				// If this is an unsolicited response starting with '*'
				if (sLine.IndexOf(IMAP_UNTAGGED_RESPONSE_PREFIX) != -1) 
				{
					// parse the line by space
					string [] asTokens;
					asTokens = sLine.Split(' ');
					if (asTokens[2] == "EXISTS") 
					{
						// The line will look like "* 2 EXISTS"
						m_nTotalMessages = Convert.ToInt32(asTokens[1]);
					}
					else if (asTokens[2] == "RECENT") 
					{
						// The line will look like "* 2 RECENT"
						m_nRecentMessages = Convert.ToInt32(asTokens[1]);
					}
					else if (asTokens[2] == "[UNSEEN") 
					{
						// The line will look like "* OK [UNSEEN 2]"
						string sUIDPart = asTokens[3].Substring(0, asTokens[3].Length-1);
						m_nFirstUnSeenMsgUID = Convert.ToInt32(sUIDPart);
					}
				}
					// If this line looks like "<command-tag> OK ..."
				else if (sLine.IndexOf(IMAP_SERVER_RESPONSE_OK) != -1) 
				{
					bResult = true;
					break;
				}
			}

			if (!bResult) 
				throw e_examine;

			string sLogStr = "TotalMessages[" + m_nTotalMessages.ToString() + "] ,";
			sLogStr += "RecentMessages[" + m_nRecentMessages.ToString() + "] ,";
			if (m_nFirstUnSeenMsgUID > 0 )
				sLogStr += "FirstUnSeenMsgUID[" + m_nFirstUnSeenMsgUID.ToString() + "] ,";
			//Log(LogTypeEnum.INFO, sLogStr);

		}

/// <summary>
/// Restore the connection using available old data
/// Select the sFolder if previously selected
/// </summary>
/// <param name="bSelectFolder">If true then it selects the folder</param>
		void Restore(bool bSelectFolder)
		{
			ImapException e_insufficiantdata = new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA);
			if (m_sHost.Length == 0 ||
				m_sUserId.Length == 0||
				m_sPassword.Length == 0)
			{
				throw e_insufficiantdata;
			}
			try
			{
				m_bIsLoggedIn = false;
				Login(m_sHost, m_nPort, m_sUserId, m_sPassword,false);
				if (bSelectFolder && m_sMailboxName.Length > 0)
				{
					if (m_bIsFolderSelected)
					{
						m_bIsFolderSelected = false;
						SelectFolder(m_sMailboxName);
					}
					else if (m_bIsFolderExamined)
					{
						m_bIsFolderExamined = false;
						ExamineFolder(m_sMailboxName);
					}
					else SelectFolder(m_sMailboxName);
				}
			}
			catch (Exception e)
			{
				throw e;
			}
			
		}

/// <summary>
/// Check if enough quota is available
/// </summary>
/// <param name="sFolderName">Mailbox folder</param>
/// <returns>true if enough mail quota</returns>
		public bool HasEnoughQuota(string sFolderName)
		{
			try 
			{
				bool bUnlimitedQuota = false;;
				int nUsedKBytes = 0;
				int nTotalKBytes = 0;
        
				GetQuota(sFolderName, ref bUnlimitedQuota,
					ref nUsedKBytes, ref nTotalKBytes);

				if (bUnlimitedQuota || (nUsedKBytes < nTotalKBytes))
					return true;
				else
					return false;
			}
			catch (ImapException e)
			{
				throw e;
			}		
		}

/// <summary>
/// Get the quota for specific folder
/// </summary>
/// <param name="sFolderName">Mailbox folder</param>
/// <param name="bUnlimitedQuota">Is unlimited quota</param>
/// <param name="nUsedKBytes">Used quota in Kbytes</param>
/// <param name="nTotalKBytes">Total quota in KBytes</param>
		public void GetQuota(string sFolderName, ref bool bUnlimitedQuota,
			ref int nUsedKBytes, ref int nTotalKBytes)
		{
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			bool bResult = false;
			bUnlimitedQuota = false;
			nUsedKBytes = 0;
			nTotalKBytes = 0;
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(false);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			if (sFolderName.Length == 0)
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			}

			ArrayList asResultArray = new ArrayList();
			string sCommand = IMAP_GETQUOTA_COMMAND;
			sCommand += " " + sFolderName +IMAP_COMMAND_EOL;
			try
			{
				eImapResponse = SendAndReceive(sCommand, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					m_sMailboxName = sFolderName;
					m_bIsFolderExamined = true;
					string quotaPrefix = IMAP_UNTAGGED_RESPONSE_PREFIX + " ";
					quotaPrefix += IMAP_QUOTA_RESPONSE + " ";
					foreach (string sLine in asResultArray)
					{
						if (sLine.StartsWith(quotaPrefix) == true)
						{
							// Find the open and close paranthesis, and extract
							// the part inside out.
							int nStart = sLine.IndexOf('(');
							int nEnd = sLine.IndexOf(')', nStart);
							if (nStart != -1 &&
								nEnd != -1 &&
								nEnd > nStart) 
							{
								string sQuota = sLine.Substring(nStart+1, nEnd-nStart-1 );
								if (sQuota.Length > 0) 
								{
									// Parse the space-delimited quota information which
									// will look like "STORAGE <used> <total>"
									string [] asArrList; // = new ArrayList();
									asArrList = sQuota.Split(' ');

									// get the used and total kbytes from these tokens
									if (asArrList.Length == 3 &&
										asArrList[0] == "STORAGE") 
									{
										nUsedKBytes = Convert.ToInt32(asArrList[1],10);;
										nTotalKBytes = Convert.ToInt32(asArrList[2],10);
									}
									else 
									{
										string error = "Invalid Quota information :" + sQuota;
										Log(LogTypeEnum.ERROR, error);
										break;
									}
								}
								else 
								{
									bUnlimitedQuota = true;
								}
							}
							else 
							{
								string error = "Invalid Quota IMAP Response : " + sLine;
								Log(LogTypeEnum.ERROR, error);
								break;
							}
						}
							// If the line looks like "<command-tag> OK ..."
						else if (sLine.IndexOf(IMAP_SERVER_RESPONSE_OK) != -1) 
						{
							bResult = true;
							break;
						}
					}

					if (!bResult) 
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_QUOTA);
					if (bUnlimitedQuota)
						Log(LogTypeEnum.INFO, "GETQUOTA quota=[unlimited].");
					else
					{
						string sLogStr ="GETQUOTA used=[" + nUsedKBytes.ToString() + 
							"], total=[" + nTotalKBytes.ToString() + "]";
						//Log(LogTypeEnum.INFO, sLogStr);
					}
				}
			}
			catch (Exception e)
			{
				throw e;
			}

		}

	    /// <summary>
	    /// Store flag
	    /// </summary>
	    /// <param name="sUid"></param>
	    /// <param name="flag"> E.g \Deleted </param>
	    /// <param name="removeFlag">Remove the flaf </param>
	    public void SetFlag(string sUid, string flag, bool removeFlag)//=false)
        {
            if (String.IsNullOrEmpty(sUid))
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM, "Invalid uid");
            }
            if (String.IsNullOrEmpty(flag))
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM, "Invalid flag");
            }
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
          

            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;

                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
                }
            }
            if (!m_bIsFolderSelected && !m_bIsFolderExamined)
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
            }
           
            ArrayList asResultArray = new ArrayList();
            string sCommand = IMAP_UIDSTORE_COMMAND;
            sCommand += " " + sUid + " " + (removeFlag?IMAP_REMOVEFLAGS_COMMAND:IMAP_SETFLAGS_COMMAND) + " " + flag + IMAP_COMMAND_EOL;
            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse != ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, asResultArray[0].ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Expunge
        /// </summary>
        public void Expunge()
        {
            
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            

            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;

                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
                }
            }
            if (!m_bIsFolderSelected && !m_bIsFolderExamined)
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
            }

            ArrayList asResultArray = new ArrayList();
            string sCommand = IMAP_EXPUNGE_COMMAND;
            sCommand += IMAP_COMMAND_EOL;
            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse != ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, asResultArray[0].ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Move message to specified folder
        /// </summary>
        /// <param name="sUid">UID of the message</param>
        /// <param name="sFolderName"> Folder where you want to move the message</param>
        public void MoveMessage(string sUid, string sFolderName)
        {
            CopyMessage(sUid, sFolderName);
            SetFlag(sUid, "\\Deleted",false);
            Expunge();
        }

       

        /// <summary>
        /// Copy Message
        /// </summary>
        /// <param name="sUid">Either UID or range of uid e.g 1:2</param>
        /// <param name="sFolderName">Folder where it needs to be copied</param>
        public void CopyMessage(string sUid, string sFolderName)
        {
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
            
            if (String.IsNullOrEmpty(sFolderName))
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM, "Invalid folder name.");
            }
            if (String.IsNullOrEmpty(sUid))
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM, "Invalid uid");
            }
            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;

                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
                }
            }
            
            if (!m_bIsFolderSelected && !m_bIsFolderExamined)
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
            }

            ArrayList asResultArray = new ArrayList();
            string sCommand = IMAP_UIDCOPY_COMMAND;
            sCommand += " " + sUid  + " " + sFolderName + IMAP_COMMAND_EOL;
            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse != ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, asResultArray[0].ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// Get the message size
        /// </summary>
        /// <param name="sUid"></param>
        /// <returns>message size</returns>
        public long GetMessageSize(string sUid)
        {
            if (String.IsNullOrEmpty(sUid))
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM, "Invalid uid");
            }
            ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;


            if (!m_bIsLoggedIn)
            {
                try
                {
                    Restore(false);
                }
                catch (ImapException e)
                {
                    if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
                        throw e;

                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
                }
            }
            if (!m_bIsFolderSelected && !m_bIsFolderExamined)
            {
                throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
            }

            ArrayList asResultArray = new ArrayList();
            string sCommand = IMAP_UIDFETCH_COMMAND;
            sCommand += " " + sUid + " " + IMAP_RFC822_SIZE_COMMAND + IMAP_COMMAND_EOL;
            try
            {
                eImapResponse = SendAndReceive(sCommand, ref asResultArray);
                if (eImapResponse != ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
                {
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, asResultArray[0].ToString());
                }
                string sLastLine = IMAP_SERVER_RESPONSE_OK;
                string sBodyStruct = "";
                bool bResult = false;
                int nStart = -1;
                foreach (string sLine in asResultArray)
                {
                    nStart = sLine.IndexOf(IMAP_FETCH_COMMAND);
                    if (sLine.StartsWith(IMAP_UNTAGGED_RESPONSE_PREFIX) &&
                        (nStart != -1))
                    {
                        sBodyStruct = sLine;
                    }
                    else if (sLine.StartsWith(sLastLine))
                    {
                        bResult = true;
                        break;
                    }
                }
                if (!bResult)
                {
                    throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHSIZE);
                }
                nStart = sBodyStruct.IndexOf(IMAP_RFC822_SIZE_COMMAND);
                int nEnd = sBodyStruct.IndexOf(")");
                string size = sBodyStruct.Substring(nStart + IMAP_RFC822_SIZE_COMMAND.Length,
                                                    nEnd - (nStart + IMAP_RFC822_SIZE_COMMAND.Length));
               
                return Convert.ToUInt32(size.Trim());

            }
            catch (Exception e)
            {
                throw e;
            }
        }



/// <summary>
/// Search the messages by specified criterias
/// </summary>
/// <param name="asSearchData">Search criterias</param>
/// <param name="bExactMatch">Is it exact search</param>
/// <param name="asSearchResult">search result</param>
		public void SearchMessage(string [] asSearchData, bool bExactMatch, ArrayList asSearchResult)
		{
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(true);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			if (!m_bIsFolderSelected && !m_bIsFolderExamined) 
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
			}
			int nCount = asSearchData.Length;
			if (nCount == 0) 
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			}
			//--------------------------
			// PREPARE SEARCH KEY/VALUE
    
			string sCommandSuffix = "";
			foreach (string sLine in asSearchData) 
			{
				if (sLine.Length == 0) 
				{
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);;
				}

				// convert to lower case once for all
				sLine.ToLower();
        
				if (sCommandSuffix.Length > 0)
					sCommandSuffix += " ";
				sCommandSuffix += sLine;
			}

			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			string sCommandString = IMAP_SEARCH_COMMAND + " " + sCommandSuffix;
			sCommandString += IMAP_COMMAND_EOL;
			ArrayList asResultArray = new ArrayList();
			try
			{
				//-----------------------
				// SEND SEARCH REQUEST
				eImapResponse = SendAndReceive(sCommandString, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					//-------------------------
					// PARSE RESPONSE
					nCount = asResultArray.Count;
					bool bResult = false;
					string sPrefix = IMAP_UNTAGGED_RESPONSE_PREFIX + " ";
					sPrefix += IMAP_SEARCH_RESPONSE;
					foreach (string sLine in asResultArray) 
					{
						int nPos  = sLine.IndexOf(sPrefix );
						if (nPos != -1) 
						{
							nPos += sPrefix.Length ;
							string sSuffix = sLine.Substring(nPos);
							sSuffix.Trim();
							string [] asSearchRes = sSuffix.Split(' ');
							foreach (string sResultLine in asSearchRes)
							{
								asSearchResult.Add(sResultLine);
							}
							bResult = true;
							break;
						}
					}
					if (!bResult) 
					{
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, sCommandSuffix);
					}
				}
				else
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_SEARCH, asResultArray[0].ToString());
			}
			catch (ImapException e)
			{
				LogOut();
				throw e;
			}	

		}
/// <summary>
/// Fetch the body for specified part
/// </summary>
/// <param name="sMessageUID"> Message uid</param>
/// <param name="sMessagePart">Message part</param>
/// <param name="aArray">Body data as Array</param>
		public void FetchPartBody(string sMessageUID,
			string sMessagePart,
			ref string sData)
		{
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(true);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			if (!m_bIsFolderSelected && !m_bIsFolderExamined) 
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
			}
			if (sMessageUID.Length == 0)
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			string sPart = sMessagePart;
			if (sPart.Length == 0 )
				sPart = IMAP_MSG_DEFAULT_PART;
			try
			{
				
				GetBody(sMessageUID,sPart, ref sData);
				
			}
			catch (ImapException e)
			{
				throw e;
			}
		}
/// <summary>
/// Fetch Header of the message uid and part
/// </summary>
/// <param name="sMessageUID"> Message UID</param>
/// <param name="sMessagePart"> Message part</param>
/// <param name="asMessageHeader">Output Array</param>
		public void FetchPartHeader(string sMessageUID,
			string sMessagePart,
			ArrayList asMessageHeader)
		{
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(true);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			if (!m_bIsFolderSelected && !m_bIsFolderExamined) 
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
			}
			if (sMessageUID.Length == 0)
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDPARAM);
			string sPart = sMessagePart;
			if (sPart.Length == 0 )
				sPart = IMAP_MSG_DEFAULT_PART;
			try 
			{
				GetHeader (sMessageUID, sPart, asMessageHeader);
			}
			catch (ImapException e)
			{
				throw e;
			}
		}

		/// <summary>
		/// 해당 UID를 가진 메세지의 구조를 출력합니다.
		/// </summary>
		/// <param name="sMessageUID">Message UID.. SelectFolder()로 찾을 수 있다. </param>
        /// <param name="oXmlWriter">해당 메서드 주석에 XmlTextWriter 사용 방법 참고</param>
        /// <param name="bFetchBody">Body 부분 도 출력할지 여부를 표시합니다.</param>
		public void FetchMessage(string sMessageUID, XmlTextWriter oXmlWriter, bool bFetchBody)
		{
            //XmlTextWriter XTW = new XmlTextWriter(@"C:\Users\김이정\Desktop\MessageInfo.xml", System.Text.Encoding.UTF8); 선언해주면 바탕화면에 xml 파일을 생성합니다.
            
			if (!m_bIsLoggedIn)
			{
				try
				{
					Restore(true);
				}
				catch (ImapException e)
				{
					if (e.Type != ImapException.ImapErrorEnum.IMAP_ERR_INSUFFICIENT_DATA)
						throw e;

					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTCONNECTED);
				}
			}
			if (!m_bIsFolderSelected && !m_bIsFolderExamined) 
			{
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_NOTSELECTED);
			}
			try 
			{
				ArrayList asMessageHeader = new ArrayList();
				GetHeader( sMessageUID, "0", asMessageHeader);
				oXmlWriter.WriteStartElement("Part");
			    oXmlWriter.WriteAttributeString("ID", "0");
				int nCount = asMessageHeader.Count;
                for (int i = 0; i < nCount; i = i + 2)
                {
                    oXmlWriter.WriteElementString(asMessageHeader[i].ToString(), asMessageHeader[i + 1].ToString());
                }
				
				if (!IsMultipart (asMessageHeader))
				{
					oXmlWriter.WriteStartElement("Part");
					oXmlWriter.WriteAttributeString("ID", "1");
				}
				else
				{
					oXmlWriter.WriteStartElement("Part");
					oXmlWriter.WriteAttributeString("ID", "0");

				}
				
				GetBodyStructure(sMessageUID, oXmlWriter, bFetchBody);
				oXmlWriter.WriteEndElement();
			}
			catch (ImapException e)
			{
				throw e;
			}
		}
        
		/// <summary>
		/// Get the Body structure of the message.
		/// If message is single part then first part is 1
		/// If message is multipart then first part is 0
		/// </summary>
		/// <param name="sMessageUID"> Message UID</param>
		/// <param name="oXmlElem"> Body structure as XmlElement</param>
		void GetBodyStructure(string sMessageUID, XmlTextWriter oXmlWriter, bool bFetchBody)
		{
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			string sCommandSuffix = sMessageUID + " " + "BODYSTRUCTURE";
			string sCommandString = IMAP_UIDFETCH_COMMAND + " " + sCommandSuffix + IMAP_COMMAND_EOL ;
			
			try
			{
				//-----------------------
				// SEND SEARCH REQUEST
				ArrayList asResultArray = new ArrayList();
				eImapResponse = SendAndReceive(sCommandString, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					string sLastLine = IMAP_SERVER_RESPONSE_OK;
					string sBodyStruct = "";
					bool bResult = false;
					int nStart = -1;
					foreach (string sLine in asResultArray)
					{
						nStart = sLine.IndexOf(IMAP_BODYSTRUCTURE_COMMAND);
						if (sLine.StartsWith(IMAP_UNTAGGED_RESPONSE_PREFIX) &&
							(nStart != -1))
						{
							sBodyStruct = sLine;
						}
						else if (sLine.StartsWith(sLastLine))
						{
							bResult = true;
							break;
						}
					}
					if (!bResult)
					{
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHBODYSTRUCT);
					}
					else if (sBodyStruct.Length == 0)
					{
						Log(LogTypeEnum.INFO, "Bodystructure is empty");
						return;
					}
					nStart = sBodyStruct.IndexOf(IMAP_BODYSTRUCTURE_COMMAND);
					sBodyStruct = sBodyStruct.Substring(nStart + IMAP_BODYSTRUCTURE_COMMAND.Length);
					int nEnd = sBodyStruct.LastIndexOf(")");
					if (nEnd == -1)
					{
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHBODYSTRUCT);
					}
					sBodyStruct = sBodyStruct.Substring(0, nEnd);
					string sPartPrefix = "";
					if (!ParseBodyStructure(sMessageUID, ref sBodyStruct, oXmlWriter, sPartPrefix, bFetchBody))
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHBODYSTRUCT);
				}
				else
				{
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG, sCommandSuffix );
				}
			
			}
			catch (ImapException e)
			{
				LogOut();
				throw e;
			}
		}

		/// <summary>
		/// Parse the bodystructure and store as XML Element
		/// </summary>
		/// <param name="sBodyStruct">Bosy Structure</param>
		/// <param name="oXmlBodyPart">Body Structure in XML</param>
		/// <param name="sPartPrefix">Part Prefix</param>
		/// <returns>true/false</returns>
		bool ParseBodyStructure(string sMessageUID, ref string sBodyStruct, XmlTextWriter oXmlBodyPart,
			string sPartPrefix, bool bFetchBody)
		{
			
			bool bMultiPart = false;
			string sTemp = "";
			ArrayList asAttrs = new ArrayList();
			sBodyStruct = sBodyStruct.Trim();

			//Check if this is NIL
			if (IsNilString (ref sBodyStruct))
				return true;
			//Look for '('
			if (sBodyStruct[0] == '(')
			{
				//Check if multipart or singlepart.
				//Multipart will have another '(' here
				// and single part will not.
				char ch;
				ch = sBodyStruct[1];
				if (ch != '(')
				{
					//Singal part
					if (ch == ')')
					{
						sBodyStruct = sBodyStruct.Substring(2);
						return true;
					}
					//remove opening paranthesis
					sBodyStruct = sBodyStruct.Substring(1);
					string sType = "";
					string sSubType = "";
					if (!GetContentType(ref sBodyStruct, ref sType, ref sSubType, ref sTemp))
					{
						return false;
					}
					asAttrs.Add(IMAP_MESSAGE_CONTENT_TYPE);
					asAttrs.Add(sTemp);

					// Message-id (optional)
					if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
					{
						Log(LogTypeEnum.ERROR, "Failed getting Message Id.");
						return false;
					}
					if (sTemp.Length > 0) 
					{
						asAttrs.Add(IMAP_MESSAGE_ID);
						asAttrs.Add(sTemp);
					}
					// Content-Description (optional)
					if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
					{
						Log(LogTypeEnum.ERROR, "Failed getting the Content Desc.");
						return false;
					}
					if (sTemp.Length > 0) 
					{
						asAttrs.Add(IMAP_MESSAGE_CONTENT_DESC);
						asAttrs.Add(sTemp);
					}

					// Content-Transfer-Encoding
					if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
					{
						Log(LogTypeEnum.ERROR, "Failed getting the Content Encoding.");
						return false;
					}
					asAttrs.Add(IMAP_MESSAGE_CONTENT_ENCODING);
					asAttrs.Add(sTemp);

					// Content Size in bytes
					if (!ParseString( ref sBodyStruct, ref sTemp )) 
					{
						Log(LogTypeEnum.ERROR, "Failed getting the Content Size.");
						return false;
					}
					asAttrs.Add(IMAP_MESSAGE_CONTENT_SIZE);
					asAttrs.Add(sTemp);
					sTemp = sType + "/" + sSubType;
					if (sTemp.ToLower() == IMAP_MESSAGE_RFC822.ToLower()) //email attachment
					{
						if (!ParseEnvelope(ref sBodyStruct, asAttrs )) 
						{
							Log(LogTypeEnum.ERROR, "Failed getting the Message Envelope.");
							return false;
						}

						if (!ParseBodyStructure(sMessageUID, ref sBodyStruct, oXmlBodyPart,
							sPartPrefix, bFetchBody )) 
						{
							Log (LogTypeEnum.ERROR, "Failed getting Attached Message.");
							return false;
						}
						// No of Lines in the message
						if (!ParseString(ref sBodyStruct, ref sTemp )) 
						{
							Log(LogTypeEnum.ERROR, "Failed getting the Content Lines.");
							return false;
						}
						if (sTemp.Length > 0) 
						{
							asAttrs.Add(IMAP_MESSAGE_CONTENT_LINES);
							asAttrs.Add(sTemp);
						}
					}
					else if (sType == "text") //simple text
					{
						// No of Lines in the message
						if (!ParseString(ref sBodyStruct, ref sTemp )) 
						{
							Log(LogTypeEnum.ERROR, "Failed getting the Content Lines.");
							return false;
						}
						if (sTemp.Length > 0) 
						{
							asAttrs.Add(IMAP_MESSAGE_CONTENT_LINES);
							asAttrs.Add(sTemp);
						}
					}
					// MD5 CRC Error Check
					// Don't know what to do with it
					if (sBodyStruct[0] == ' ') 
					{
						if (!ParseString( ref sBodyStruct, ref sTemp ))
						   return false;
					}
				}
				else // MULTIPART
				{
					bMultiPart = true;
					// remove the open paranthesis
					sBodyStruct = sBodyStruct.Substring(1);
					uint nPartNumber = 0;
					string sPartNumber= "";
					do 
					{
						// prepare next part number
						nPartNumber++;
                
						if (sPartPrefix.Length > 0) 
							sPartNumber = sPartPrefix + "." +  nPartNumber.ToString();
						else
							sPartNumber = nPartNumber.ToString();

						//XmlElement oXmlChildPart;
						oXmlBodyPart.WriteStartElement("Part");
						oXmlBodyPart.WriteAttributeString("ID",sPartNumber);
						// add a new child to the part with
						// an empty attribute array. This array will be filled
						// in the "if" condition block.
						int nCount = asAttrs.Count;
						for (int i = 0; i < nCount; i = i + 2)
						{
							oXmlBodyPart.WriteElementString(asAttrs[i].ToString(),asAttrs[i + 1].ToString());
						}
						if (sPartNumber.Length > 0 && 
							sPartNumber != "0" &&
							bFetchBody == true)
						{
							try
							{
								string sData = "";
								GetBody(sMessageUID, sPartNumber, ref sData);
								if (sData.Length > 0 &&
									((sData.ToLower()).IndexOf(IMAP_MESSAGE_CONTENT_TYPE.ToLower()) == -1))
								{
									oXmlBodyPart.WriteElementString("DATA", sData);
								}
							}
							catch (ImapException e)
							{
                                Log(LogTypeEnum.ERROR, "Exception:Invalid Body Structure. Error:" + e.Message);
								return false;
							}
						}
						
						
						// add a new child to the part with
						// an empty attribute array. This array will be filled
						// in the "if" condition block.
						//oXmlBodyPart.AppendChild(oXmlChildPart);
						// parse this body part
						if (!ParseBodyStructure(sMessageUID, ref sBodyStruct, oXmlBodyPart,
							sPartNumber, bFetchBody)) 
						{
							return false;
						}
					  oXmlBodyPart.WriteEndElement();
					}
					while (sBodyStruct[0] == '('); // For each body part
					// Content-type
					string sType = IMAP_MESSAGE_MULTIPART;
					string sSubType = "";
					if (!GetContentType(ref sBodyStruct, ref sType, ref sSubType,
						ref sTemp )) 
					{
						return false;
					}
					asAttrs.Add(IMAP_MESSAGE_CONTENT_TYPE);
					asAttrs.Add(sTemp);
				}
				//----------------------------------
				// COMMON FOR SINGLE AND MULTI PART
        
				// Disposition
				if (sBodyStruct[0] == ' ') 
				{
					if (!GetContentDisposition(ref sBodyStruct, ref sTemp )) 
					{
						Log(LogTypeEnum.ERROR, "Failed getting the Content Disp.");
						return false;
					}
					if (sTemp.Length > 0) 
					{
						asAttrs.Add(IMAP_MESSAGE_CONTENT_DISP);
						asAttrs.Add(sTemp);
					}
				}
				// Language
				if (sBodyStruct[0] == ' ')
				{
					if (!ParseLanguage(ref sBodyStruct, ref sTemp ))
						return false;
				}
				// Extension data
				while (sBodyStruct[0] == ' ')
					if (!ParseExtension(ref sBodyStruct, ref sTemp ))
						return false;

				// this is the end of the body part
				if (!FindAndRemove(ref sBodyStruct, ')' ))
					return false;
            
				// Finally, set the attribute array to the part
				// EXCEPTION : if multipart and this is the root
				// part, the header is already prepared in the
				// GetBodyStructure function and hence DO NOT set it.
        
				if (!bMultiPart || sPartPrefix.Length > 0)
				{
					int nCount = asAttrs.Count;
					for (int i = 0; i < nCount ; i= i+2)
					{
						oXmlBodyPart.WriteElementString(asAttrs[i].ToString(), asAttrs[i+1].ToString());
					}
					
				}
				return true;
			}

			Log (LogTypeEnum.ERROR, "Invalid Body Structure");
			return false;
		}
/// <summary>
/// Get the message body for specified part
/// </summary>
/// <param name="sMessageUid">Message uid</param>
/// <param name="sPartNumber">Body part</param>
/// <param name="aArray">Out data</param>
		void GetBody(string sMessageUid, string sPartNumber, ref string sData)
		{
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			string sCommandSuffix = "";
            sCommandSuffix = sMessageUid + " " + "BODY[" + sPartNumber + "]";
			string sCommandString = IMAP_UIDFETCH_COMMAND + " " + sCommandSuffix + IMAP_COMMAND_EOL ;
		
			try
			{
				//-----------------------
				// SEND SEARCH REQUEST
				ArrayList asResultArray = new ArrayList();
				eImapResponse = SendAndReceiveByNumLines(sCommandString, ref asResultArray, 1);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					//-------------------------
					// PARSE RESPONSE
					string sLastLine = IMAP_COMMAND_IDENTIFIER + " " + IMAP_OK_RESPONSE;
					string sLine = asResultArray[0].ToString();
					if (!sLine.StartsWith(IMAP_UNTAGGED_RESPONSE_PREFIX))
					{
						string sLog = "InValid Message Response " + sLine + ".";
						Log (LogTypeEnum.ERROR, sLog);
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG);
					}
					long lMessageSize = GetResponseSize(sLine);
					if (lMessageSize == 0L)
					{
						string sLog = "InValid Message Response " + sLine + ".";
						Log (LogTypeEnum.ERROR, sLog);
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG);
					}
                    sData = "";
					ReceiveBuffer(ref sData,Convert.ToInt32(lMessageSize));
					if (sData.Length == 0) 
					{
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG, sCommandSuffix ); 
					}
                    //Convert.FromBase64String(sData).ToString();
					eImapResponse = Receive(ref asResultArray);
					if (eImapResponse != ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
						throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG, sCommandSuffix );
		
                   /***
					int nCount = asResultArray.Count;
					for (int i = 1; i < nCount; i++)
					{
						string sTmpData = asResultArray[i].ToString();
						if (sTmpData.Length > 0)
						{
							if (sTmpData[0] == ')' ||
								(sTmpData.IndexOf(IMAP_SERVER_RESPONSE_OK) != -1))
							{
								break;
							}
							else
								sData += sTmpData;
						}
						
					}****/
				}
				else
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG, sCommandSuffix );
			}
			catch (ImapException e)
			{
				LogOut();
				throw e;
			}	
		}

/// <summary>
/// Get the header for specific partNumber and Message UID
/// </summary>
/// <param name="sMessageUid">Unique Identifier of message</param>
/// <param name="sPartNumber"> Message part number</param>
/// <param name="asMessageHeader">Return array </param>
		void GetHeader (string sMessageUid, string sPartNumber, ArrayList asMessageHeader)
		{
			asMessageHeader.Clear();
			ImapResponseEnum eImapResponse = ImapResponseEnum.IMAP_SUCCESS_RESPONSE;
			string sCommandSuffix = "";
			if (sPartNumber == "0")
			{
				sCommandSuffix = sMessageUid + " " + "BODY[HEADER]" ;
			}
			else
			{
				sCommandSuffix = sMessageUid + " " + "BODY[" + sPartNumber + ".MIME]";
			}
			string sCommandString = IMAP_UIDFETCH_COMMAND + " " + sCommandSuffix + IMAP_COMMAND_EOL ;
		
			try
			{
				//-----------------------
				// SEND SEARCH REQUEST
				ArrayList asResultArray = new ArrayList();
				eImapResponse = SendAndReceive(sCommandString, ref asResultArray);
				if (eImapResponse == ImapResponseEnum.IMAP_SUCCESS_RESPONSE)
				{
					//-------------------------
					// PARSE RESPONSE
					string sKey = "";
					string sValue = "";
					string sLastLine = IMAP_SERVER_RESPONSE_OK;
					foreach (string sLine in asResultArray)
					{
						if (sLine.Length <= 0 ||
							sLine.StartsWith(IMAP_UNTAGGED_RESPONSE_PREFIX) ||
							sLine == ")" )
						{
							continue;
						}
						else if(sLine.StartsWith(sLastLine))
						{
							break;

						}
						int nPos = sLine.IndexOf(" ");
						if (nPos != -1)
						{
							string sTmpLine = sLine.Substring(0, nPos);
							nPos = sTmpLine.IndexOf(":");
						}
						if (nPos != -1)
						{
							if (sKey.Length > 0 )
							{
								asMessageHeader.Add(sKey);
								asMessageHeader.Add(sValue);
							}
							sKey = sLine.Substring(0, nPos).Trim();
							sValue = sLine.Substring(nPos + 1).Trim();
						}
						else
						{
							sValue += sLine.Trim();
						}
					}
					if (sKey.Length > 0 )
					{
						asMessageHeader.Add(sKey);
						asMessageHeader.Add(sValue);
					}
					
				}
				else
					throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_FETCHMSG, sCommandSuffix );
			}
			catch (ImapException e)
			{
				LogOut();
				throw e;
			}	


		}
/// <summary>
/// Check if this message is multipart
/// To Identify multipart message, the content-type is either
/// multipart or rfc822
/// </summary>
/// <param name="asHeader"></param>
/// <returns></returns>
		public bool IsMultipart(ArrayList asHeader)
		{	
			for (int i = 0 ; i < asHeader.Count; i = i+ 2)
			{
				if ( asHeader[i].ToString().ToLower() == IMAP_MESSAGE_CONTENT_TYPE.ToLower())
				{
					string sValue = asHeader[i+1].ToString();
					sValue = sValue.ToLower();
					if (sValue.StartsWith( IMAP_MESSAGE_MULTIPART.ToLower() ) ||
						sValue.StartsWith( IMAP_MESSAGE_RFC822.ToLower() ))
					{
						return true;
					}
					else
						return false;
				}
			}
			return false;
		}

		/// <summary>
		/// Returns true if starts with NIL
		/// </summary>
		/// <param name="sBodyStruct">Body Structure</param>
		/// <returns>true/false</returns>
		bool IsNilString(ref string sBodyStruct)
		{
			string sSub = sBodyStruct.Substring(0, 3);
			if (sSub == IMAP_MESSAGE_NIL ) 
			{
				sBodyStruct = sBodyStruct.Substring(3);
				return true;
			}
			return false;
		}
		/// <summary>
		/// Get the content type
		/// </summary>
		/// <param name="sBodyStruct">Body Structure</param>
		/// <param name="sType">Content Type</param>
		/// <param name="sSubType">Sub Type</param>
		/// <param name="sContentType">Content Type Value</param>
		/// <returns>True/false</returns>
		bool GetContentType(ref string sBodyStruct,
			ref string sType,
			ref string sSubType,
			ref string sContentType)
		{
			sContentType = IMAP_PLAIN_TEXT;

			// get the type and the subtype strings from body struct
			// If not found, set it to the default value plain/text.

			if (sType.Length < 1) 
			{
				if (!ParseQuotedString( ref sBodyStruct, ref sType )) 
				{
					Log(LogTypeEnum.ERROR, "Failed getting Content-Type.");
					return false;
				}
			}
			sSubType = "";
			if (!ParseQuotedString( ref sBodyStruct, ref sSubType )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting Content-Sub-Type.");
				return false;
			}
    
			if (sType.Length > 0 && sSubType.Length > 0 ) 
			{
				sContentType = sType + "/" + sSubType;
			}
    
			// Add extra parameters (if any) to the Content-type
			ArrayList asParam = new ArrayList();
			if (!ParseParameters( ref sBodyStruct, asParam )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting Content-Type Parameters.");
				return false;
			}
			for (int i=0; i < asParam.Count; i+=2) 
			{
				string sTemp = "; " + asParam[i].ToString() + "=\"" + asParam[i+1].ToString() + "\"";
				sContentType += sTemp;
			}
			return true;
		}
		/// <summary>
		/// Get Content Disposition
		/// </summary>
		/// <param name="sBodyStruct"> Body Structure</param>
		/// <param name="sDisp">Content Disposition</param>
		/// <returns>true if success</returns>
		bool GetContentDisposition(ref string sBodyStruct,
			ref string sDisp)
		{
			sDisp = "";
			
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// find and remove opening paranthesis
			if (!FindAndRemove( ref sBodyStruct, '(' ))
				return false;

			// get the content disposition type (inline/attachment)
			if (!ParseQuotedString( ref sBodyStruct, ref sDisp)) 
			{
				Log (LogTypeEnum.ERROR, "Failed getting Content Disposition.");
				return false;
			}
			// get the associated parameters if any
			ArrayList asParam = new ArrayList();
			if (!ParseParameters( ref sBodyStruct, asParam )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting Content Disposition params.");
				return false;
			}
			// prepare the content-disposition
			string sTemp = "";
			for (int i=0; i < asParam.Count; i+=2) 
			{
				sTemp = "; " + asParam[i].ToString() + "=\"" + asParam[i+1].ToString() + "\"";
				sDisp += sTemp;
			}
			// remove the closing paranthesis
			return FindAndRemove( ref sBodyStruct, ')' );
		}
		/// <summary>
		/// Parse the quoted string in body structure
		/// </summary>
		/// <param name="sBodyStruct">Body Structure</param>
		/// <param name="sString">"Quoted string</param>
		/// <returns></returns>
		bool ParseQuotedString(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;;

			if (sBodyStruct[0] == '"') 
			{
				// extract the part within quotes
				char ch;
				int nEnd;
				for (nEnd = 1; (ch = sBodyStruct[nEnd]) != '"'; nEnd++) 
				{
					if (ch == '\\') 
						nEnd++;
				}
				sString = sBodyStruct.Substring( 1, nEnd-1 );
				sBodyStruct = sBodyStruct.Substring( nEnd+1 );
				return true;
			}
			string sLog = "InValid Body Structure " + sBodyStruct + ".";
			Log( LogTypeEnum.ERROR, sLog);
			return false;
		}
		/// <summary>
		/// Parse the string (seperated by spaces or parenthesis)
		/// </summary>
		/// <param name="sBodyStruct">Body Struct</param>
		/// <param name="sString">string</param>
		/// <returns></returns>
		bool ParseString(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();
			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// extract the literal as whole looking for a
			// space or closing paranthesis character
			char ch;
			int nEnd, nLen;
			nLen = sBodyStruct.Length;

			for (nEnd = 0; nEnd < nLen; nEnd++) 
			{
				ch = sBodyStruct[nEnd];

				if (ch == ' ' || ch == ')') 
					break;
			}

			if (nEnd > 0) 
			{
				sString = sBodyStruct.Substring(0, nEnd);
				sBodyStruct = sBodyStruct.Substring( nEnd );
			}
			return true;
		}
/// <summary>
/// Parse the language or list of languages in body structure
/// </summary>
/// <param name="sBodyStruct">Bosy structure</param>
/// <param name="sString">Languages</param>
/// <returns>true if success</returns>
		
		bool ParseLanguage(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			if (sBodyStruct[0] == '(') 
			{ // Language list

				// remove the opening paranthesis
				if (!FindAndRemove( ref sBodyStruct, '('))
					return false;

				// TO DO
				// Logic for parsing language list is not yet
				// written. To be added in the future.

				// remove the closing paranthesis
				if (!FindAndRemove( ref sBodyStruct, ')'))
					return false;
			}
			else 
			{ // One or no language

				if (!ParseQuotedString(ref sBodyStruct, ref sString)) 
				{
					Log(LogTypeEnum.ERROR, "Failed getting Content Language.");
					return false;
				}
			}
        
			return true;
		}
/// <summary>
/// Parse the parameter in body structure
/// </summary>
/// <param name="sBodyStruct">Body structure</param>
/// <param name="asParams">parameter</param>
/// <returns>true if success</returns>
		bool ParseParameters(ref string sBodyStruct,
			ArrayList asParams)
		{
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// remove the opening paranthesis
			if (!FindAndRemove(ref sBodyStruct, '('))
				return false;
    
			string sName = "";
			string sValue = "";
			while (sBodyStruct[0] != ')') 
			{
        
				// Name
				if (!ParseQuotedString( ref sBodyStruct, ref sName )) 
				{
					Log(LogTypeEnum.ERROR, "Invalid Body Parameter Name.");
					return false;
				}
        
				// Value
				if (!ParseQuotedString(ref  sBodyStruct, ref sValue )) 
				{
					Log ( LogTypeEnum.ERROR, "Invalid Body Parameter Value.");
					return false;
				}
				asParams.Add(sName);
				asParams.Add(sValue);
			}

			// remove the closing paranthesis
			return FindAndRemove(ref sBodyStruct, ')');
		}
/// <summary>
/// Parse the extension in body structure
/// </summary>
/// <param name="sBodyStruct">body structure</param>
/// <param name="sString">extension</param>
/// <returns>true if success</returns>
		bool ParseExtension(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// TO DO
			// Dont know what to do with the data.

			return true;
		}
/// <summary>
/// Parse the address string
/// </summary>
/// <param name="sBodyStruct">body structure</param>
/// <param name="sString">address</param>
/// <returns>true if success</returns>
		bool ParseAddressList(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// remove the opening paranthesis
			if (!FindAndRemove( ref sBodyStruct, '('))
				return false;

			// process each address
			string sAddress = "";
			while (sBodyStruct[0] == '(') 
			{ 

				// Get each address in the list
				if (!ParseAddress(ref sBodyStruct, ref sAddress)) 
				{
					return true;
				}

				// prepare the address list (as comma separated
				// list of addresses).
				if (sAddress.Length > 0) 
				{
					if (sString.Length > 0) 
						sString += ", ";
					sString += sAddress;
				}

				sBodyStruct = sBodyStruct.Trim();
			}

			// remove the closing paranthesis
			return FindAndRemove( ref sBodyStruct, ')');
		}
/// <summary>
/// Parse one address and format the string
/// </summary>
/// <param name="sBodyStruct">body structure</param>
/// <param name="sString">address</param>
/// <returns>true if success</returns>
		bool ParseAddress(ref string sBodyStruct, ref string sString)
		{
			sString = "";
    
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct)) 
				return true;

			// remove the opening paranthesis
			if (!FindAndRemove( ref sBodyStruct, '('))
				return false;

			string sPersonal = "";
			string sEmailId = "";
			string sEmailDomain = "";
			string sTemp = "";
    
			// Personal Name
			if (!ParseQuotedString( ref sBodyStruct, ref sPersonal )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting the Personal Name.");
				return false;
			}
			// At Domain List (Right now, don't know what to do with this)
			if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
			{
				Log (LogTypeEnum.ERROR, "Failed getting the Domain List.");
				return false;
			}
			// Email Id
			if (!ParseQuotedString( ref sBodyStruct, ref sEmailId )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting the Email Id.");
				return false;
			}
			// Email Domain
			if (!ParseQuotedString( ref sBodyStruct, ref sEmailDomain )) 
			{
				Log(LogTypeEnum.ERROR, "Failed getting the Email Domain.");
				return false;
			}

			if (sEmailId.Length > 0) 
			{
				if (sPersonal.Length > 0) 
				{
					if (sEmailDomain.Length > 0) 
					{
						sString = sPersonal + " <" +
							      sEmailId  + "@" + 
							      sEmailDomain + ">";
					}   
					else 
					{
						sString = sPersonal + " <" +
								  sEmailId + ">";
					}
				}
				else 
				{
					if (sEmailDomain.Length > 0) 
					{
						sString = sEmailId + "@" + sEmailDomain;
					}
					else 
					{
						sString = sEmailId;
					}    
				}
			}

			// remove the closing paranthesis
			return FindAndRemove(ref sBodyStruct, ')');
		}

		bool ParseEnvelope(ref string sBodyStruct,
			ArrayList asAttrs)
		{
			// remove any spaces at the beginning and the end
			sBodyStruct = sBodyStruct.Trim();

			// check if this is NIL
			if (IsNilString(ref sBodyStruct ))
				return true;

			// look for '(' character
			if (!FindAndRemove(ref sBodyStruct, '('))
				return false;

			string sTemp = "";
			// Date
			if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
			{
				Log( LogTypeEnum.ERROR, "Invalid Message Envelope Date.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_DATE_TAG );
				asAttrs.Add(sTemp);
			}

			// Subject
			if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope Subject.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_SUBJECT_TAG);
				asAttrs.Add(sTemp );
			}

			// From
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.IMAP, "Invalid Message Envelope From.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_FROM_TAG);
				asAttrs.Add(sTemp);
			}
    
			// Sender
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope Sender.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_SENDER_TAG);
				asAttrs.Add(sTemp);
			}
        
			// ReplyTo
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope Reply-To.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_REPLY_TO_TAG);
				asAttrs.Add(sTemp);
			}
        
			// To
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.IMAP, "Invalid Message Envelope To.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_TO_TAG);
				asAttrs.Add(sTemp);
			}

			// Cc
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope CC.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_CC_TAG);
				asAttrs.Add(sTemp);
			}

			// Bcc
			if (!ParseAddressList(ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope BCC.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_BCC_TAG);
				asAttrs.Add(sTemp);
			}

			// In-Reply-To
			if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope In-Reply-To.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_HEADER_IN_REPLY_TO_TAG);
				asAttrs.Add(sTemp);
			}

			// Message Id
			if (!ParseQuotedString( ref sBodyStruct, ref sTemp )) 
			{
				Log(LogTypeEnum.ERROR, "Invalid Message Envelope Message Id.");
				return false;
			}
			if (sTemp.Length > 0) 
			{
				asAttrs.Add(IMAP_MESSAGE_ID);
				asAttrs.Add(sTemp);
			}

			// remove the closing paranthesis
			return FindAndRemove(ref sBodyStruct, ')' );
		}
/// <summary>
/// find the given character and remove
/// </summary>
/// <param name="sBodyStruct">body structure</param>
/// <param name="ch">first character to find and remove</param>
/// <returns>true if success</returns>
		bool FindAndRemove(ref string sBodyStruct, char ch)
		{
			sBodyStruct = sBodyStruct.Trim();
			if (sBodyStruct[0] != ch) 
			{
				string sLog = "Invalid Body Structure " + sBodyStruct + ".";
				Log(LogTypeEnum.ERROR, sLog);
				return false;
			}

			// remove character
			sBodyStruct = sBodyStruct.Substring(1);

			return true;
		}
/// <summary>
/// Get the Size of the fetch command response
/// response will look like "{<size>}"
/// </summary>
/// <param name="sResponse"></param>
/// <returns></returns>
		long GetResponseSize(string sResponse)
		{
			// check if there is a size element
			// if not, then the message part number is wrong

			if (sResponse.IndexOf(IMAP_MESSAGE_NIL) != -1) 
			{
				Log(LogTypeEnum.ERROR, "Size 0. No Message after this.");
				return 0L;
			}

			
			int nStart = sResponse.IndexOf('{');
			if (nStart == -1) 
			{
				string sLog = "Invalid size in Response " + sResponse + ".";
				Log(LogTypeEnum.ERROR,sLog);
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDHEADER);
			}
			int nEnd = sResponse.IndexOf('}');
			if (nEnd == -1 || nEnd < nStart) 
			{
				string sLog = "Invalid size in Response " + sResponse + ".";
				Log(LogTypeEnum.ERROR,sLog);
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDHEADER);
			}

			string sSize = sResponse.Substring( nStart+1, (nEnd - nStart -1));
			long nSize = Convert.ToInt64(sSize, 10 );

			if ( nSize <= 0L ) 
			{
				string sLog = "Invalid size in Response " + sResponse + ".";
				Log(LogTypeEnum.ERROR,sLog);
				throw new ImapException(ImapException.ImapErrorEnum.IMAP_ERR_INVALIDHEADER);
			}

			return nSize;
		}








	}
}



