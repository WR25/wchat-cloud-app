using Radzen.Blazor;
using Radzen;
using System;
using WhatsappCloudApp.Shared;

using Newtonsoft.Json;
using Ctc = WhatsappCloudApp.Shared.Contact;
using Microsoft.AspNetCore.Components;

namespace WhatsappCloudApp.Client.Pages.TeamComponent
{
    public partial class ContactTeam
    {
        RadzenUpload upload;
        List<Ctc>contacts = new List<Ctc>();
        int progress;
        bool showProgress;
        bool showComplete;
        string completionMessage;
        bool cancelUpload = false;

        void CompleteUpload(UploadCompleteEventArgs args)
        {
            if (!args.Cancelled)
                completionMessage = "Upload Complete!";
            else
                completionMessage = "Upload Cancelled!";

            showProgress = false;
            showComplete = true;
        }

        void TrackProgress(UploadProgressArgs args)
        {
            showProgress = true;
            showComplete = false;
            progress = args.Progress;

            // cancel upload
            args.Cancel = cancelUpload;

            // reset cancel flag
            cancelUpload = false;
        }

        void CancelUpload()
        {
            cancelUpload = true;
        }

        int customParameter = 1;

        void OnChange(UploadChangeEventArgs args, string name)
        {
            foreach (var file in args.Files)
            {
               
            }
        }

        void OnProgress(UploadProgressArgs args, string name)
        {

            if (args.Progress == 100)
            {
                foreach (var file in args.Files)
                {
                }
            }
        }

        void OnComplete(UploadCompleteEventArgs args)
        {

            try
            {
                if (!args.Cancelled)
                {

                    var gg = args.RawResponse;


                    contacts = JsonConvert.DeserializeObject<List<Ctc>>(gg);

                    Console.WriteLine(gg);
                    Console.WriteLine(contacts.First().Id);
                    
                }
                else
                    completionMessage = "Upload Cancelled!";


            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);

            }
            
            DialogService.Close();
        }
    }
}
