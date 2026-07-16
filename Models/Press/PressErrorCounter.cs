namespace IoT_Engineering_Dashboard.Models.Press
{
    public class PressErrorCounter
    {
        public int TotalErrors { get; set; }
        public int Count { get; set; }
        public int Emergency { get; set; }
        public int FeedBar { get; set; }
        public int Motion { get; set; }
        public int OverRun { get; set; }
        public int Pusher { get; set; }
        public int Sequencer { get; set; }
    }
}
