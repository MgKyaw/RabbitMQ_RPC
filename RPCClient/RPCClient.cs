
string correlationId = Guid.NewGuid().ToString();
var props = new BasicProperties
{
    CorrelationId = correlationId,
    ReplyTo = _replyQueueName
};

var tcs = new TaskCompletionSource<string>(
        TaskCreationOptions.RunContinuationsAsynchronously);
_callbackMapper.TryAdd(correlationId, tcs);

var messageBytes = Encoding.UTF8.GetBytes(message);
await _channel.BasicPublishAsync(exchange: string.Empty, routingKey: QUEUE_NAME,
    mandatory: true, basicProperties: props, body: messageBytes);
    