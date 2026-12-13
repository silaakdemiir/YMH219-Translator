using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class CeviriServisi
    {

        private HttpClient istemci = new HttpClient();

        public CeviriServisi()
        {
            // 10 saniyede cevap gelmezse istek iptal olsun
            istemci.Timeout = TimeSpan.FromSeconds(10);
        }
        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
           
            string dilCifti = kaynakDil + "|" + hedefDil;

            string adres = "https://api.mymemory.translated.net/get?q="
                           + Uri.EscapeDataString(metin)
                           + "&langpair="
                           + Uri.EscapeDataString(dilCifti);

       
            string cevap = await istemci.GetStringAsync(adres);

            JsonDocument belge = JsonDocument.Parse(cevap);
            string ceviri = belge.RootElement
                                 .GetProperty("responseData")
                                 .GetProperty("translatedText")
                                 .GetString();

            return ceviri;
        }
    }
}