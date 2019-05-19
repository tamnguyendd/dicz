using DicModels.Models;
using Dictionary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Dictionary.Repositories
{
    public class WordRepository
    {
        public List<WordsModelObject> Search(SearchWordModel searchObj)
        {
            using (var ctx = new DicZEntities())
            {
                // return list words
                var listWords = ctx.Words.AsNoTracking().Where(
                    w => w.delFlg == false && (
                        w.name.Contains(searchObj.searchMyWord) ||
                        w.romaji.Contains(searchObj.searchMyWord) ||
                        w.hiragana.Contains(searchObj.searchMyWord)))
                .Select(w => new WordsModelObject()
                {
                    id = w.id,
                    name = w.name,
                    mean = w.mean,
                    userId = w.userId,
                    insertDate = w.insertDate,
                    updateDate = w.updateDate,
                    delFlg = w.delFlg
                }).OrderByDescending(w => w.insertDate).ToList();

                return listWords;
            }
        }
    }
}