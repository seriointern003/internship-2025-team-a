using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Internship.Repositories.Entities
{
    /// <summary>
    /// 環境テーブル
    /// </summary>
    [Table("environment")]
    public class Environment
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
        /// 温度
        /// </summary>
        [Required, Column("temperature", TypeName = "decimal(3,1)")]
        public decimal Temperature { get; set; }

        /// <summary>
        /// 湿度
        /// </summary>
        [Required, Column("humidity", TypeName = "decimal(3,1)")]
        public decimal Humidity { get; set; }

        /// <summary>
        /// 不快指数
        /// </summary>
        [Required, Column("discomfort", TypeName = "decimal(3,1)")]
        public decimal Discomfort { get; set; }

    }
}
