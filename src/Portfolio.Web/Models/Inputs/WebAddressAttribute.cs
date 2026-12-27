using System.ComponentModel.DataAnnotations;
using Portfolio.Core.Rules;

namespace Portfolio.Web.Models;

public class WebAddressAttribute() : ValidationAttribute("Enter a full address that starts with https://")
{
    public override bool IsValid(object? value) => value is null or "" || WebAddress.IsSafe(value as string);
}
