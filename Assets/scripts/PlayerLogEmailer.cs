using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MimeKit;
using System.IO;
using MailKit.Net.Smtp;
using MailKit.Security;
using System;
using System.Threading.Tasks;
using System.Threading;

public class PlayerLogEmailer
{
   
    public static async Task<bool> SendEmail(String username, int numberMatch, String [] attachmentsPath, bool isTheLogFromGameplay, bool isTheLogFromDemographics, Action<bool> onComplete)//this first bool means that the log is from gameplay not dispositional flow or demographics
    {
        Debug.Log("start writing e-mail to send with datalog. attachments length" + attachmentsPath.Length);
        var message = new MimeMessage();
        message.From.Add( new MailboxAddress( "HH - Email Sender", "flowtris@outlook.com" ) );//do not use gmail here
        message.To.Add( new MailboxAddress( "HH - Email Receiver", "flowtris@outlook.com" ) );//do not use gmail here
        String subjectIsGamePlayOrSurvey;
        if(isTheLogFromGameplay == true)
        {
            subjectIsGamePlayOrSurvey = "player match log";
        }
        else{
            //this is from dispositional flow or demographics survey
            if(isTheLogFromDemographics == true)
            {
                subjectIsGamePlayOrSurvey = "demographics log";
            }
            else
            {
                subjectIsGamePlayOrSurvey = "dispositional log";
            }
            
        }
        message.Subject = "data log from player " + username + ". Match #" + numberMatch + ". " + subjectIsGamePlayOrSurvey;
        Debug.Log("e-mail with player log subject=" + "data log from player " + username + ". Match #" + numberMatch);
 
        var multipartBody = new Multipart( "mixed" );
        {
            /*var textPart = new TextPart( "plain" )//this is the e-mail text part
            {
                Text = @"Message Text here!"
            };
            multipartBody.Add( textPart );*/
            foreach(String attachmentPath in attachmentsPath)
            {
                Debug.Log("this message has an attachment csv in path=" + attachmentPath);
                var attachmentPart = new MimePart("text", "csv")
                {
                    Content = new MimeContent(File.OpenRead(attachmentPath), ContentEncoding.Default),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = Path.GetFileName(attachmentPath)
                };
                multipartBody.Add(attachmentPart);
            }
        }
        message.Body = multipartBody;
 
        using ( var client = new SmtpClient() )
        {
            // This section must be changed based on your sender's email host
            // Do not use Gmail
            for (int retry = 0; retry < 5; retry++)
            {
                try
                {
                    //old sending progress
                    //client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    //client.Authenticate("flowtrisphillip@gmail.com", "gackyhllubzxopzr");
                    //client.Send(message);
                    //client.Disconnect(true);
                    client.Timeout = 30000;
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls).ConfigureAwait(false);
                    await client.AuthenticateAsync("flowtrisphillip@gmail.com", "gackyhllubzxopzr").ConfigureAwait(false);
                    await client.SendAsync(message).ConfigureAwait(false);
                    await client.DisconnectAsync(true).ConfigureAwait(false);
                    Debug.Log("Sent email");
                    onComplete?.Invoke(true);




                    return true;

                }
                catch (Exception e) {
                    Debug.LogError("Email send failed (attempt " + (retry + 1) + "): " + e.ToString());
                    if (retry < 5 - 1)
                    {
                        await Task.Delay(3000);
                    }
                    else
                    {

                        return false; // All retries failed
                    }
                }
                
                



            }
            
        }

        return false;
    }

    public static async Task<bool> SendEmailNotTheEndOfTheGame(String username, int numberMatch, String[] attachmentsPath, bool isTheLogFromGameplay, bool isTheLogFromDemographics, bool isTheLogFromTCLE)//this first bool means that the log is from gameplay not dispositional flow or demographics
    {
        Debug.Log("start writing e-mail to send with datalog. attachments length" + attachmentsPath.Length);
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("HH - Email Sender", "flowtris@outlook.com"));//do not use gmail here
        message.To.Add(new MailboxAddress("HH - Email Receiver", "flowtris@outlook.com"));//do not use gmail here
        String subjectIsGamePlayOrSurvey;
        if (isTheLogFromGameplay == true)
        {
            subjectIsGamePlayOrSurvey = "player match log";
        }
        else
        {
            //this is from dispositional flow or demographics survey
            if (isTheLogFromDemographics == true)
            {
                subjectIsGamePlayOrSurvey = "demographics log";
            }
            else if (isTheLogFromTCLE == true)
            {
                subjectIsGamePlayOrSurvey = "TCLE log";
            }
            else
            {
                subjectIsGamePlayOrSurvey = "dispositional log";
            }

        }
        message.Subject = "data log from player " + username + ". Match #" + numberMatch + ". " + subjectIsGamePlayOrSurvey;
        Debug.Log("e-mail with player log subject=" + "data log from player " + username + ". Match #" + numberMatch);

        var multipartBody = new Multipart("mixed");
        {
            /*var textPart = new TextPart( "plain" )//this is the e-mail text part
            {
                Text = @"Message Text here!"
            };
            multipartBody.Add( textPart );*/
            foreach (String attachmentPath in attachmentsPath)
            {
                Debug.Log("this message has an attachment csv in path=" + attachmentPath);
                var attachmentPart = new MimePart("text", "csv")
                {
                    Content = new MimeContent(File.OpenRead(attachmentPath), ContentEncoding.Default),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = Path.GetFileName(attachmentPath)
                };
                multipartBody.Add(attachmentPart);
            }
        }
        message.Body = multipartBody;

        using (var client = new SmtpClient())
        {
            // This section must be changed based on your sender's email host
            // Do not use Gmail
            for (int retry = 0; retry < 5; retry++)
            {
                try
                {
                    //old sending progress
                    //client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    //client.Authenticate("flowtrisphillip@gmail.com", "gackyhllubzxopzr");
                    //client.Send(message);
                    //client.Disconnect(true);
                    client.Timeout = 30000;
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls).ConfigureAwait(false);
                    await client.AuthenticateAsync("flowtrisphillip@gmail.com", "gackyhllubzxopzr").ConfigureAwait(false);
                    await client.SendAsync(message).ConfigureAwait(false);
                    await client.DisconnectAsync(true).ConfigureAwait(false);
                    Debug.Log("Sent email");




                    return true;

                }
                catch (Exception e)
                {
                    Debug.LogError("Email send failed (attempt " + (retry + 1) + "): " + e.ToString());
                    if (retry < 5 - 1)
                    {
                        await Task.Delay(3000);
                    }
                    else
                    {

                        return false; // All retries failed
                    }
                }





            }

        }

        return false;
    }

}
