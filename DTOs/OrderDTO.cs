using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDTOGet(int Sum, DateOnly Date,int Quantity,List<string> ProductsName ,string UserName);
    public record OrderDTOPost(int Sum, DateOnly Date,int UserId);
}
