namespace SchoolManagement.API.Middleware;
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger){ public async Task Invoke(HttpContext context){ try{ await next(context);} catch(Exception ex){ logger.LogError(ex,"Unhandled"); context.Response.StatusCode=500; await context.Response.WriteAsJsonAsync(new{message="An error occurred."}); }}}
