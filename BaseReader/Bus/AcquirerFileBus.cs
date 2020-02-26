using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.ServiceBus.Messaging;

namespace BaseReader.Bus
{
    public class BusHelper
    {
        const string ConnectionString = "Endpoint=sb://veripag-conciliation.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=Q5+cK7zWa5Bbq+NdNb/+v0FyGOKNhX90+YapA+9c6Bk=";

        public void SendToBus(object serializableObject, string queueName)
        {
            var client = QueueClient.CreateFromConnectionString(ConnectionString, queueName);
            var message = new BrokeredMessage(serializableObject);

            client.Send(message);
        }

        public void SendToConciliationSub(object serializableObject)
        {
            var client = QueueClient.CreateFromConnectionString(ConnectionString, "conciliation-confirm-split-webhook");
            var message = new BrokeredMessage(serializableObject);

            client.Send(message);
        }
    }
}
