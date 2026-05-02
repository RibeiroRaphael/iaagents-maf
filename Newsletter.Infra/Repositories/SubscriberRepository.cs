using Newsletter.Core.Models;
using Newsletter.Core.Repositories.Abstractions;

namespace Newsletter.Infra.Repositories;

public class SubscriberRepository : ISubscriberRepository
{

    public async Task<IEnumerable<Subscriber>> GetAllAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(150, cancellationToken);
        return
        [
            new Subscriber(Name: "Raphael Ribeiro", Email: "raphaelribeiro331@gmail.com"),
            new Subscriber(Name: "João Silva", Email: "jsilva@gmail.com"),
            new Subscriber(Name: "Antônio Lemos", Email: "antoniolemos@gmail.com"),
            new Subscriber(Name: "Rodrigo Cardoso", Email: "cardosorodrigo@gmail.com"),
            new Subscriber(Name: "Edson Junior", Email: "edsonjunior@gmail.com"),
        ];
    }
}