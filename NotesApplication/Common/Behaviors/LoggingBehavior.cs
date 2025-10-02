using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Serilog;
using NotesApplication.Interfaces;


namespace NotesApplication.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse>:IPipelineBehavior<TRequest, TResponse> where TRequest: IRequest<TResponse>
    {
        ICurrentUserService _currentUserService;
        public LoggingBehavior(ICurrentUserService currentUserService)=>_currentUserService = currentUserService;
        


        public async Task<TResponse> Handle(TRequest request,  RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requsetName = typeof(TRequest).Name;
            var userId = _currentUserService.UserId;
            Log.Information("Notes Request: {Name} {@UserId} {@Request}",
                requsetName, userId, request);
            var response = await next();
            return response;
        }
    }
}
