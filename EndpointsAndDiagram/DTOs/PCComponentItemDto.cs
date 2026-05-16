namespace EndpointsAndDiagram.DTOs
{
    public class PCComponentItemDto
    {
        public int Amount { get; set; }
        public ComponentDetailDto Component { get; set; } = null!;
    }
}