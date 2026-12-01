using System.ComponentModel;
using Crm.Models;
using Crm.Services;
using ModelContextProtocol.Server;

namespace Crm.Tools;

// MCP tools for customers. Like the API endpoints, the service comes from DI.
// The Description texts are what the AI reads to choose a tool, so they matter.
[McpServerToolType]
public static class CustomerTools
{
    [McpServerTool, Description("Search customers by free text (name, email or company) and/or status. Returns all customers if no filter is given.")]
    public static List<Customer> SearchCustomers(
        ICustomerService customerService,
        [Description("Text to search for in name, email and company")] string? text = null,
        [Description("Lead, Active or Inactive")] string? status = null)
    {
        return customerService.Search(text, status);
    }
}