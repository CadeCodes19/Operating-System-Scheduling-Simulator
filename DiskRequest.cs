namespace SchedulingSimulator
{
    public class DiskRequest
    {
        public int Cylinder { get; set; }

        public DiskRequest(int cylinder)
        {
            Cylinder = cylinder;
        }
    }
}
