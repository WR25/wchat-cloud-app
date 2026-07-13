namespace WhatsappCloudApp.Client.Service.BlockService
{
    public interface IBlockService
    {
        public List<Block> Blocks { get; set; }
        Task GetListBlcok();
        Task<bool> IsNumberBlocked(string number);
        Task DeblcokNumber(string number);
    }
}
