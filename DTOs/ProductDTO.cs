using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDTO(int ProductId, string Name, int Price, string Image, string Description);
}
