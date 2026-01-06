namespace LumaSync.Models
{

    class BaseResponse
    {
        public string code { get; set; }
        public string message { get; set; }
    }
    class SyncResponse : BaseResponse
    {
        public string t1 { get; set; }
        public string t2 { get; set; }
    }
    class Job
    {
        public string id { get; set; }
        public string sondaName { get; set; }
    }
    class JobResposta : BaseResponse
    {
        public Job job { get; set; }
    }
}