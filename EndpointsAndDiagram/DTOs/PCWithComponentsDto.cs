using System.Collections.Generic;

namespace EndpointsAndDiagram.DTOs
{
    public class PCWithComponentsDto : PCDto
    {
        public List<PCComponentItemDto> Components { get; set; } = new();
    }
}