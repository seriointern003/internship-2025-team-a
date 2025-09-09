using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Internship.Repositories.Entities
{
    /// <summary>
    /// ファン
    /// </summary>
    [Table("fan")]
    public class Fan
    {
        /// <summary>
        /// データID
        /// </summary>
        [Key, Required, Column("data_id", TypeName = "int"), DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataId { get; set; }

        /// <summary>
        /// データ取得日時
        /// </summary>
        [Required, Column("data_time", TypeName = "datetimeoffset")]
        public DateTimeOffset DataTime { get; set; }

        /// <summary>
        /// 実行中
        /// </summary>
        [Required, Column("running", TypeName = "bit")]
        public bool Running { get; set; }
    }
}
