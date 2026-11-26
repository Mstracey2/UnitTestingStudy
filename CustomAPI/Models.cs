using System;
using System.Security.Cryptography.X509Certificates;

namespace CustomAPI.Models;


public class VehicleModel
{
    public int ModelNumber {get; set;}

    public string Brand{get; set;} = "";

    public string Type{get; set;} = "";

    public decimal Price{get; set;}

    
}