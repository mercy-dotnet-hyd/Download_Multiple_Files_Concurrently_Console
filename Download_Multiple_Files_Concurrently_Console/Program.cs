using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Download_Multiple_Files_Concurrently_Console
{
    internal class Program
    {
        static void Main()
        {
            RunDownloads().GetAwaiter().GetResult();
        }

        static async Task RunDownloads()
        {
            List<string> urls = new List<string>
        {
            // Image URLs
            "https://www.pixelstalk.net/wp-content/uploads/2016/10/Nature-background-free-download.jpg",
            "https://images.pexels.com/photos/4964846/pexels-photo-4964846.jpeg?cs=srgb&dl=pexels-moshiur-rahman-bijoy-4964846.jpg&fm=jpg%22",
            "https://img.freepik.com/premium-photo/white-rabbit-grass_972290-3267.jpg",
 
            // PDF file URL
            "https://riptutorial.com/Download/dot-net-framework.pdf",
            "https://getsamplefiles.com/download/pdf/sample-1.pdf",
            //Json file URL
            "https://samples-files.com/samples/code/json/sample1.json"
        };

            string outputFolder = AppDomain.CurrentDomain.BaseDirectory;

            Stopwatch stopwatch = Stopwatch.StartNew();

            using (HttpClient client = new HttpClient())
            {
                List<Task> tasks = new List<Task>();

                foreach (var url in urls)
                {
                    tasks.Add(Task.Run(() => DownloadFile(client, url, outputFolder)));
                }

                await Task.WhenAll(tasks);
            }

            stopwatch.Stop();
            Console.WriteLine($"\n✅ All downloads completed in {stopwatch.ElapsedMilliseconds} ms.");
        }

        static async Task DownloadFile(HttpClient client, string url, string outputFolder)
        {
            try
            {
                string fileName = Path.GetFileName(new Uri(url).LocalPath);

                if (string.IsNullOrEmpty(fileName))
                    fileName = Guid.NewGuid().ToString() + ".dat";

                string destinationPath = Path.Combine(outputFolder, fileName);

                byte[] data = await client.GetByteArrayAsync(url);

                System.IO.File.WriteAllBytes(destinationPath, data);

                Console.WriteLine($"Downloaded: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error downloading {url}: {ex.Message}");
            }
        }
    }
}
