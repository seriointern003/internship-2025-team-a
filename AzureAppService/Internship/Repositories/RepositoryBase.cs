namespace Internship.Repositories
{
    /// <summary>
    /// リポジトリ
    /// </summary>
    public class RepositoryBase
    {
        /// <summary>
        /// 環境リポジトリ
        /// </summary>
        public EnvironmentRepository EnvironmentRepository { get; set; }

        /// <summary>
        /// ファンリポジトリ
        /// </summary>
        public FanRepository FanRepository { get; set; }

        /// <summary>
        /// DBコンテキスト
        /// </summary>
        private InternshipDbContext DbContext = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="dbContext">DBコンテキスト</param>
        public RepositoryBase(InternshipDbContext dbContext)
        {
            this.DbContext = dbContext;
            this.EnvironmentRepository = new EnvironmentRepository(this.DbContext);
            this.FanRepository = new FanRepository(this.DbContext);
        }
    }
}
