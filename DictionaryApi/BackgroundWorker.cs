using DicModels.Models;
using Dictionary.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Dictionary
{
    public class BackgroundWorker
    {
        public async Task<CancellationToken> ConvertToHiraRomaji(Words word, CancellationToken cancellationToken = default(CancellationToken))
        {
            var log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            log.Debug("ConvertToHiraRomaji?word.id= " + word.id);

            try
            {
                using (var ctx = new DicZEntities())
                {
                    var yahooRs = await YahooApi.Seach(new SearchWordOnline() { keySearch = word.name });
                    if (yahooRs != null && !String.IsNullOrWhiteSpace(yahooRs.hiragana))
                    {
                        word.hiragana = yahooRs.hiragana;
                        word.romaji = JapanseseText.Convert(word.hiragana, ConvertMode.Romaji);
                        word.isConvertTo = true;

                        // save change database.
                        ctx.Entry(word).State = System.Data.Entity.EntityState.Modified;
                        await ctx.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Debug(ex.Message);
            }
            return cancellationToken;
        }
    }
}