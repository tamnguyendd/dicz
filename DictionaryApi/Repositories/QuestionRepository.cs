using DicModels.Models;
using DicModels.Models.ImportFile;
using DicModels.Models.Quesion;
using Dictionary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Dictionary.Repositories
{
    public class QuestionRepository
    {

    /// <summary>
    /// from excel data mapping to Model View,
    /// after that we will use data anotation to validate.
    /// </summary>
    /// <param name="modelList"></param>
    /// <returns></returns>
        private List<ImportQuestionModelView> mapping(List<ImportQuestionModel> modelList)
        {
            if (modelList != null && modelList.Any())
            {
                var returnData = new List<ImportQuestionModelView>();

                int tempInt = 0;
                int row = -1;
                foreach (var record in modelList)
                {
                    row++;

                    var data = new ImportQuestionModelView();
                    data.rowIndex = DicModels.TextLabel.Row + " [" + row + "]";

                    /// <summary>Japanese level</summary>
                    if (int.TryParse(record.level, out tempInt))
                    {
                        data.level_id = Convert.ToInt32(record.level);
                    }

                    /// <summary>Chapter</summary>
                    if (int.TryParse(record.chapter, out tempInt))
                    {
                        data.chapter_id = Convert.ToInt32(record.chapter);
                    }

                    /// <summary>PartNo</summary>
                    if (int.TryParse(record.part, out tempInt))
                    {
                        data.part_no = Convert.ToInt32(record.part);
                    }

                    /// <summary>Part Description</summary>
                    data.part_description = record.part_description;

                    /// <summary>Question No</summary>
                    if (int.TryParse(record.question, out tempInt))
                    {
                        data.question_no = Convert.ToInt32(record.question);
                    }

                    /// <summary>Question Description</summary>
                    data.question_description = record.question_description;

                    /// <summary>Option A</summary>
                    data.option_A = record.option_A;

                    /// <summary>Option B</summary>
                    data.option_B = record.option_B;

                    /// <summary>Option C</summary>
                    data.option_C = record.option_C;

                    /// <summary>Option D</summary>
                    data.option_D = record.option_D;

                    /// <summary>Answer</summary>
                    data.answer = record.answer;

                    returnData.Add(data);
                }

                return returnData;
            }
            else
            {
                return null;
            }
        }

        public string Import(List<ImportQuestionModel> modelList)
        {

            return "";
        }

        /// <summary>
        /// get list questions
        /// </summary>
        /// <returns></returns>
        public List<QuestionViewModel> Get(QuestionModel model)
        {
            using (var ctx = new DicZEntities())
            {
                return ctx.questions
                    .Where(q => q.N_level == model.level && q.chapter == model.chapter)
                    .Select(q => new QuestionViewModel()
                    {
                        id = q.id,
                        N_level = q.N_level,
                        chapter = q.chapter,
                        part = q.part,
                        part_desc = q.part_desc,
                        question = q.question,
                        question_desc = q.question_desc,
                        option_A = q.option_A,
                        option_B = q.option_B,
                        option_C = q.option_C,
                        option_D = q.option_D,
                        answer = q.answer
                    }).ToList();
            }
        }
    }
}