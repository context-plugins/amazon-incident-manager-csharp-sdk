# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIncidentManagerClient](src/AmazonIncidentManager/AmazonIncidentManagerClient.cs)

## ContactApi

> Source: [ContactApi](src/AmazonIncidentManager/Api/ContactApi.cs)

<details>
<summary><code>Task CreateContact(CreateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Contacts are either the contacts that Incident Manager engages during an incident or the escalation plans that Incident Manager uses to engage contacts in phases during an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactApi.CreateContact(new CreateContactOperationRequest
    {
        XAmzTarget = XAmzTarget.SsmContactsCreateContact,
    });
}
catch (ApiException<CreateContactError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactOperationRequest](src/AmazonIncidentManager/Requests/ContactApi/CreateContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateContactError](src/AmazonIncidentManager/Errors/CreateContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteContact(DeleteContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To remove a contact from Incident Manager, you can delete the contact. However, deleting a contact does not remove it from escalation plans and related response plans. Deleting an escalation plan also does not remove it from all related response plans. To modify an escalation plan, we recommend using the UpdateContact action to specify a different existing contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactApi.DeleteContact(new DeleteContactOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteContact.SsmContactsDeleteContact,
    });
}
catch (ApiException<DeleteContactError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactOperationRequest](src/AmazonIncidentManager/Requests/ContactApi/DeleteContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteContactError](src/AmazonIncidentManager/Errors/DeleteContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetContact(GetContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the specified contact or escalation plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactApi.GetContact(new GetContactOperationRequest
    {
        XAmzTarget = XAmzTargetGetContact.SsmContactsGetContact,
    });
}
catch (ApiException<GetContactError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactOperationRequest](src/AmazonIncidentManager/Requests/ContactApi/GetContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetContactError](src/AmazonIncidentManager/Errors/GetContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContacts(ListContactsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all contacts and escalation plans in Incident Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactApi.ListContacts(new ListContactsOperationRequest
    {
        XAmzTarget = XAmzTargetListContacts.SsmContactsListContacts,
    });
}
catch (ApiException<ListContactsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactsOperationRequest](src/AmazonIncidentManager/Requests/ContactApi/ListContactsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListContactsError](src/AmazonIncidentManager/Errors/ListContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContact(UpdateContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the contact or escalation plan specified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactApi.UpdateContact(new UpdateContactOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateContact.SsmContactsUpdateContact,
    });
}
catch (ApiException<UpdateContactError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactOperationRequest](src/AmazonIncidentManager/Requests/ContactApi/UpdateContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateContactError](src/AmazonIncidentManager/Errors/UpdateContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContactChannelApi

> Source: [ContactChannelApi](src/AmazonIncidentManager/Api/ContactChannelApi.cs)

<details>
<summary><code>Task CreateContactChannel(CreateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A contact channel is the method that Incident Manager uses to engage your contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactChannelApi.CreateContactChannel(new CreateContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerContactChannelApi.SsmContactsCreateContactChannel,
    });
}
catch (ApiException<CreateContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactChannelOperationRequest](src/AmazonIncidentManager/Requests/ContactChannelApi/CreateContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateContactChannelError](src/AmazonIncidentManager/Errors/CreateContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteContactChannel(DeleteContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To stop receiving engagements on a contact channel, you can delete the channel from a contact. Deleting the contact channel does not remove it from the contact's engagement plan, but the stage that includes the channel will be ignored. If you delete the only contact channel for a contact, you'll no longer be able to engage that contact during an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactChannelApi.DeleteContactChannel(new DeleteContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteContactChannel.SsmContactsDeleteContactChannel,
    });
}
catch (ApiException<DeleteContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactChannelOperationRequest](src/AmazonIncidentManager/Requests/ContactChannelApi/DeleteContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteContactChannelError](src/AmazonIncidentManager/Errors/DeleteContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetContactChannel(GetContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List details about a specific contact channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactChannelApi.GetContactChannel(new GetContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetGetContactChannel.SsmContactsGetContactChannel,
    });
}
catch (ApiException<GetContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactChannelOperationRequest](src/AmazonIncidentManager/Requests/ContactChannelApi/GetContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetContactChannelError](src/AmazonIncidentManager/Errors/GetContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContactChannels(ListContactChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all contact channels for the specified contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactChannelApi.ListContactChannels(new ListContactChannelsOperationRequest
    {
        XAmzTarget = XAmzTargetListContactChannels.SsmContactsListContactChannels,
    });
}
catch (ApiException<ListContactChannelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactChannelsOperationRequest](src/AmazonIncidentManager/Requests/ContactChannelApi/ListContactChannelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListContactChannelsError](src/AmazonIncidentManager/Errors/ListContactChannelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContactChannel(UpdateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a contact's contact channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContactChannelApi.UpdateContactChannel(new UpdateContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateContactChannel.SsmContactsUpdateContactChannel,
    });
}
catch (ApiException<UpdateContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactChannelOperationRequest](src/AmazonIncidentManager/Requests/ContactChannelApi/UpdateContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateContactChannelError](src/AmazonIncidentManager/Errors/UpdateContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CreateReplicationSet

> Source: [CreateReplicationSet](src/AmazonIncidentManager/Api/CreateReplicationSet.cs)

<details>
<summary><code>Task&lt;CreateReplicationSetOutput&gt; CreateReplicationSetInvoke(CreateReplicationSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A replication set replicates and encrypts your data to the provided Regions with the provided KMS key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CreateReplicationSet.CreateReplicationSetInvoke(
        new CreateReplicationSetOperationRequest());
    // TODO: Handle 'response' of type CreateReplicationSetOutput
}
catch (ApiException<CreateReplicationSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationSetOperationRequest](src/AmazonIncidentManager/Requests/CreateReplicationSet/CreateReplicationSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateReplicationSetOutput](src/AmazonIncidentManager/Models/CreateReplicationSetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationSetError](src/AmazonIncidentManager/Errors/CreateReplicationSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CreateResponsePlan

> Source: [CreateResponsePlan](src/AmazonIncidentManager/Api/CreateResponsePlan.cs)

<details>
<summary><code>Task&lt;CreateResponsePlanOutput&gt; CreateResponsePlanInvoke(CreateResponsePlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a response plan that automates the initial response to incidents. A response plan engages contacts, starts chat channel collaboration, and initiates runbooks at the beginning of an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CreateResponsePlan.CreateResponsePlanInvoke(new CreateResponsePlanOperationRequest());
    // TODO: Handle 'response' of type CreateResponsePlanOutput
}
catch (ApiException<CreateResponsePlanError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResponsePlanOperationRequest](src/AmazonIncidentManager/Requests/CreateResponsePlan/CreateResponsePlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateResponsePlanOutput](src/AmazonIncidentManager/Models/CreateResponsePlanOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateResponsePlanError](src/AmazonIncidentManager/Errors/CreateResponsePlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CreateTimelineEvent

> Source: [CreateTimelineEvent](src/AmazonIncidentManager/Api/CreateTimelineEvent.cs)

<details>
<summary><code>Task&lt;CreateTimelineEventOutput&gt; CreateTimelineEventInvoke(CreateTimelineEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom timeline event on the incident details page of an incident record. Incident Manager automatically creates timeline events that mark key moments during an incident. You can create custom timeline events to mark important events that Incident Manager can detect automatically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CreateTimelineEvent.CreateTimelineEventInvoke(
        new CreateTimelineEventOperationRequest());
    // TODO: Handle 'response' of type CreateTimelineEventOutput
}
catch (ApiException<CreateTimelineEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTimelineEventOperationRequest](src/AmazonIncidentManager/Requests/CreateTimelineEvent/CreateTimelineEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTimelineEventOutput](src/AmazonIncidentManager/Models/CreateTimelineEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateTimelineEventError](src/AmazonIncidentManager/Errors/CreateTimelineEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeleteIncidentRecord

> Source: [DeleteIncidentRecord](src/AmazonIncidentManager/Api/DeleteIncidentRecord.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIncidentRecordInvoke(DeleteIncidentRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an incident record from Incident Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeleteIncidentRecord.DeleteIncidentRecordInvoke(
        new DeleteIncidentRecordOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIncidentRecordError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIncidentRecordOperationRequest](src/AmazonIncidentManager/Requests/DeleteIncidentRecord/DeleteIncidentRecordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteIncidentRecordError](src/AmazonIncidentManager/Errors/DeleteIncidentRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeleteResponsePlan

> Source: [DeleteResponsePlan](src/AmazonIncidentManager/Api/DeleteResponsePlan.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResponsePlanInvoke(DeleteResponsePlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified response plan. Deleting a response plan stops all linked CloudWatch alarms and EventBridge events from creating an incident with this response plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeleteResponsePlan.DeleteResponsePlanInvoke(new DeleteResponsePlanOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResponsePlanError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResponsePlanOperationRequest](src/AmazonIncidentManager/Requests/DeleteResponsePlan/DeleteResponsePlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteResponsePlanError](src/AmazonIncidentManager/Errors/DeleteResponsePlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeleteTimelineEvent

> Source: [DeleteTimelineEvent](src/AmazonIncidentManager/Api/DeleteTimelineEvent.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTimelineEventInvoke(DeleteTimelineEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a timeline event from an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DeleteTimelineEvent.DeleteTimelineEventInvoke(
        new DeleteTimelineEventOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTimelineEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTimelineEventOperationRequest](src/AmazonIncidentManager/Requests/DeleteTimelineEvent/DeleteTimelineEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteTimelineEventError](src/AmazonIncidentManager/Errors/DeleteTimelineEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deletereplicationset

> Source: [Deletereplicationset](src/AmazonIncidentManager/Api/Deletereplicationset.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteReplicationSet(DeleteReplicationSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes all Regions in your replication set. Deleting the replication set deletes all Incident Manager data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deletereplicationset.DeleteReplicationSet(new DeleteReplicationSetRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteReplicationSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationSetRequest](src/AmazonIncidentManager/Requests/Deletereplicationset/DeleteReplicationSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationSetError](src/AmazonIncidentManager/Errors/DeleteReplicationSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deleteresourcepolicy

> Source: [Deleteresourcepolicy](src/AmazonIncidentManager/Api/Deleteresourcepolicy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource policy that Resource Access Manager uses to share your Incident Manager resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deleteresourcepolicy.DeleteResourcePolicy(new DeleteResourcePolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyOperationRequest](src/AmazonIncidentManager/Requests/Deleteresourcepolicy/DeleteResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonIncidentManager/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EngagementApi

> Source: [EngagementApi](src/AmazonIncidentManager/Api/EngagementApi.cs)

<details>
<summary><code>Task DescribeEngagement(DescribeEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Incident Manager uses engagements to engage contacts and escalation plans during an incident. Use this command to describe the engagement that occurred during an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EngagementApi.DescribeEngagement(new DescribeEngagementOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerEngagementApi.SsmContactsDescribeEngagement,
    });
}
catch (ApiException<DescribeEngagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngagementOperationRequest](src/AmazonIncidentManager/Requests/EngagementApi/DescribeEngagementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DescribeEngagementError](src/AmazonIncidentManager/Errors/DescribeEngagementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEngagements(ListEngagementsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all engagements that have happened in an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EngagementApi.ListEngagements(new ListEngagementsOperationRequest
    {
        XAmzTarget = XAmzTargetListEngagements.SsmContactsListEngagements,
    });
}
catch (ApiException<ListEngagementsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEngagementsOperationRequest](src/AmazonIncidentManager/Requests/EngagementApi/ListEngagementsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListEngagementsError](src/AmazonIncidentManager/Errors/ListEngagementsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartEngagement(StartEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an engagement to a contact or escalation plan. The engagement engages each contact specified in the incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EngagementApi.StartEngagement(new StartEngagementOperationRequest
    {
        XAmzTarget = XAmzTargetStartEngagement.SsmContactsStartEngagement,
    });
}
catch (ApiException<StartEngagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartEngagementOperationRequest](src/AmazonIncidentManager/Requests/EngagementApi/StartEngagementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[StartEngagementError](src/AmazonIncidentManager/Errors/StartEngagementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopEngagement(StopEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an engagement before it finishes the final stage of the escalation plan or engagement plan. Further contacts aren't engaged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EngagementApi.StopEngagement(new StopEngagementOperationRequest
    {
        XAmzTarget = XAmzTargetStopEngagement.SsmContactsStopEngagement,
    });
}
catch (ApiException<StopEngagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopEngagementOperationRequest](src/AmazonIncidentManager/Requests/EngagementApi/StopEngagementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[StopEngagementError](src/AmazonIncidentManager/Errors/StopEngagementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getincidentrecord

> Source: [Getincidentrecord](src/AmazonIncidentManager/Api/Getincidentrecord.cs)

<details>
<summary><code>Task&lt;GetIncidentRecordOutput&gt; GetIncidentRecord(GetIncidentRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details for the specified incident record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getincidentrecord.GetIncidentRecord(new GetIncidentRecordRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetIncidentRecordOutput
}
catch (ApiException<GetIncidentRecordError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIncidentRecordRequest](src/AmazonIncidentManager/Requests/Getincidentrecord/GetIncidentRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIncidentRecordOutput](src/AmazonIncidentManager/Models/GetIncidentRecordOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetIncidentRecordError](src/AmazonIncidentManager/Errors/GetIncidentRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getreplicationset

> Source: [Getreplicationset](src/AmazonIncidentManager/Api/Getreplicationset.cs)

<details>
<summary><code>Task&lt;GetReplicationSetOutput&gt; GetReplicationSet(GetReplicationSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve your Incident Manager replication set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getreplicationset.GetReplicationSet(new GetReplicationSetRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetReplicationSetOutput
}
catch (ApiException<GetReplicationSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReplicationSetRequest](src/AmazonIncidentManager/Requests/Getreplicationset/GetReplicationSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReplicationSetOutput](src/AmazonIncidentManager/Models/GetReplicationSetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetReplicationSetError](src/AmazonIncidentManager/Errors/GetReplicationSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getresourcepolicies

> Source: [Getresourcepolicies](src/AmazonIncidentManager/Api/Getresourcepolicies.cs)

<details>
<summary><code>Task&lt;GetResourcePoliciesOutput&gt; GetResourcePolicies(GetResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource policies attached to the specified response plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getresourcepolicies.GetResourcePolicies(new GetResourcePoliciesOperationRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetResourcePoliciesOutput
}
catch (ApiException<GetResourcePoliciesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePoliciesOperationRequest](src/AmazonIncidentManager/Requests/Getresourcepolicies/GetResourcePoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePoliciesOutput](src/AmazonIncidentManager/Models/GetResourcePoliciesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetResourcePoliciesError](src/AmazonIncidentManager/Errors/GetResourcePoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Getresponseplan

> Source: [Getresponseplan](src/AmazonIncidentManager/Api/Getresponseplan.cs)

<details>
<summary><code>Task&lt;GetResponsePlanOutput&gt; GetResponsePlan(GetResponsePlanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the details of the specified response plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Getresponseplan.GetResponsePlan(new GetResponsePlanRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetResponsePlanOutput
}
catch (ApiException<GetResponsePlanError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResponsePlanRequest](src/AmazonIncidentManager/Requests/Getresponseplan/GetResponsePlanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResponsePlanOutput](src/AmazonIncidentManager/Models/GetResponsePlanOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetResponsePlanError](src/AmazonIncidentManager/Errors/GetResponsePlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Gettimelineevent

> Source: [Gettimelineevent](src/AmazonIncidentManager/Api/Gettimelineevent.cs)

<details>
<summary><code>Task&lt;GetTimelineEventOutput&gt; GetTimelineEvent(GetTimelineEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a timeline event based on its ID and incident record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gettimelineevent.GetTimelineEvent(new GetTimelineEventRequest
    {
        IncidentRecordArn = "some example string",
        EventId = "some example string",
    });
    // TODO: Handle 'response' of type GetTimelineEventOutput
}
catch (ApiException<GetTimelineEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTimelineEventRequest](src/AmazonIncidentManager/Requests/Gettimelineevent/GetTimelineEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTimelineEventOutput](src/AmazonIncidentManager/Models/GetTimelineEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetTimelineEventError](src/AmazonIncidentManager/Errors/GetTimelineEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListIncidentRecords

> Source: [ListIncidentRecords](src/AmazonIncidentManager/Api/ListIncidentRecords.cs)

<details>
<summary><code>Task&lt;ListIncidentRecordsOutput&gt; ListIncidentRecordsInvoke(ListIncidentRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all incident records in your account. Use this command to retrieve the Amazon Resource Name (ARN) of the incident record you want to update.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListIncidentRecords.ListIncidentRecordsInvoke(
        new ListIncidentRecordsOperationRequest());
    // TODO: Handle 'response' of type ListIncidentRecordsOutput
}
catch (ApiException<ListIncidentRecordsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIncidentRecordsOperationRequest](src/AmazonIncidentManager/Requests/ListIncidentRecords/ListIncidentRecordsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIncidentRecordsOutput](src/AmazonIncidentManager/Models/ListIncidentRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListIncidentRecordsError](src/AmazonIncidentManager/Errors/ListIncidentRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListRelatedItems

> Source: [ListRelatedItems](src/AmazonIncidentManager/Api/ListRelatedItems.cs)

<details>
<summary><code>Task&lt;ListRelatedItemsOutput&gt; ListRelatedItemsInvoke(ListRelatedItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all related items for an incident record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListRelatedItems.ListRelatedItemsInvoke(new ListRelatedItemsOperationRequest());
    // TODO: Handle 'response' of type ListRelatedItemsOutput
}
catch (ApiException<ListRelatedItemsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRelatedItemsOperationRequest](src/AmazonIncidentManager/Requests/ListRelatedItems/ListRelatedItemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRelatedItemsOutput](src/AmazonIncidentManager/Models/ListRelatedItemsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListRelatedItemsError](src/AmazonIncidentManager/Errors/ListRelatedItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListReplicationSets

> Source: [ListReplicationSets](src/AmazonIncidentManager/Api/ListReplicationSets.cs)

<details>
<summary><code>Task&lt;ListReplicationSetsOutput&gt; ListReplicationSetsInvoke(ListReplicationSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists details about the replication set configured in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListReplicationSets.ListReplicationSetsInvoke(
        new ListReplicationSetsOperationRequest());
    // TODO: Handle 'response' of type ListReplicationSetsOutput
}
catch (ApiException<ListReplicationSetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReplicationSetsOperationRequest](src/AmazonIncidentManager/Requests/ListReplicationSets/ListReplicationSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReplicationSetsOutput](src/AmazonIncidentManager/Models/ListReplicationSetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListReplicationSetsError](src/AmazonIncidentManager/Errors/ListReplicationSetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListResponsePlans

> Source: [ListResponsePlans](src/AmazonIncidentManager/Api/ListResponsePlans.cs)

<details>
<summary><code>Task&lt;ListResponsePlansOutput&gt; ListResponsePlansInvoke(ListResponsePlansOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all response plans in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListResponsePlans.ListResponsePlansInvoke(new ListResponsePlansOperationRequest());
    // TODO: Handle 'response' of type ListResponsePlansOutput
}
catch (ApiException<ListResponsePlansError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResponsePlansOperationRequest](src/AmazonIncidentManager/Requests/ListResponsePlans/ListResponsePlansOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListResponsePlansOutput](src/AmazonIncidentManager/Models/ListResponsePlansOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListResponsePlansError](src/AmazonIncidentManager/Errors/ListResponsePlansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListTimelineEvents

> Source: [ListTimelineEvents](src/AmazonIncidentManager/Api/ListTimelineEvents.cs)

<details>
<summary><code>Task&lt;ListTimelineEventsOutput&gt; ListTimelineEventsInvoke(ListTimelineEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists timeline events for the specified incident record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListTimelineEvents.ListTimelineEventsInvoke(new ListTimelineEventsOperationRequest());
    // TODO: Handle 'response' of type ListTimelineEventsOutput
}
catch (ApiException<ListTimelineEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTimelineEventsOperationRequest](src/AmazonIncidentManager/Requests/ListTimelineEvents/ListTimelineEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTimelineEventsOutput](src/AmazonIncidentManager/Models/ListTimelineEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListTimelineEventsError](src/AmazonIncidentManager/Errors/ListTimelineEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIncidentManager/Api/Operations.cs)

<details>
<summary><code>Task ActivateContactChannel(ActivateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates a contact's contact channel. Incident Manager can't engage a contact until the contact channel has been activated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ActivateContactChannel(new ActivateContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi.SsmContactsActivateContactChannel,
    });
}
catch (ApiException<ActivateContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateContactChannelOperationRequest](src/AmazonIncidentManager/Requests/Operations/ActivateContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ActivateContactChannelError](src/AmazonIncidentManager/Errors/ActivateContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetIncidentFindingsOutput&gt; BatchGetIncidentFindings(BatchGetIncidentFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about all specified findings for an incident, including descriptive details about each finding. A finding represents a recent application environment change made by an CodeDeploy deployment or an CloudFormation stack creation or update that can be investigated as a potential cause of the incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetIncidentFindings(new BatchGetIncidentFindingsOperationRequest());
    // TODO: Handle 'response' of type BatchGetIncidentFindingsOutput
}
catch (ApiException<BatchGetIncidentFindingsApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetIncidentFindingsOperationRequest](src/AmazonIncidentManager/Requests/Operations/BatchGetIncidentFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetIncidentFindingsOutput](src/AmazonIncidentManager/Models/BatchGetIncidentFindingsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[BatchGetIncidentFindingsApiError](src/AmazonIncidentManager/Errors/BatchGetIncidentFindingsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivateContactChannel(DeactivateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To no longer receive Incident Manager engagements to a contact channel, you can deactivate the channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivateContactChannel(new DeactivateContactChannelOperationRequest
    {
        XAmzTarget = XAmzTargetDeactivateContactChannel.SsmContactsDeactivateContactChannel,
    });
}
catch (ApiException<DeactivateContactChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivateContactChannelOperationRequest](src/AmazonIncidentManager/Requests/Operations/DeactivateContactChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeactivateContactChannelError](src/AmazonIncidentManager/Errors/DeactivateContactChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetContactPolicy(GetContactPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource policies attached to the specified contact or escalation plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetContactPolicy(new GetContactPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetContactPolicy.SsmContactsGetContactPolicy,
    });
}
catch (ApiException<GetContactPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactPolicyOperationRequest](src/AmazonIncidentManager/Requests/Operations/GetContactPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetContactPolicyError](src/AmazonIncidentManager/Errors/GetContactPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIncidentFindingsOutput&gt; ListIncidentFindings(ListIncidentFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the IDs of findings, plus their last modified times, that have been identified for a specified incident. A finding represents a recent application environment change made by an CloudFormation stack creation or update or an CodeDeploy deployment that can be investigated as a potential cause of the incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListIncidentFindings(new ListIncidentFindingsOperationRequest());
    // TODO: Handle 'response' of type ListIncidentFindingsOutput
}
catch (ApiException<ListIncidentFindingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIncidentFindingsOperationRequest](src/AmazonIncidentManager/Requests/Operations/ListIncidentFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIncidentFindingsOutput](src/AmazonIncidentManager/Models/ListIncidentFindingsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListIncidentFindingsError](src/AmazonIncidentManager/Errors/ListIncidentFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPageReceipts(ListPageReceiptsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the engagements to contact channels that have been acknowledged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPageReceipts(new ListPageReceiptsOperationRequest
    {
        XAmzTarget = XAmzTargetListPageReceipts.SsmContactsListPageReceipts,
    });
}
catch (ApiException<ListPageReceiptsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPageReceiptsOperationRequest](src/AmazonIncidentManager/Requests/Operations/ListPageReceiptsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListPageReceiptsError](src/AmazonIncidentManager/Errors/ListPageReceiptsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPageResolutions(ListPageResolutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the resolution path of an engagement. For example, the escalation plan engaged in an incident might target an on-call schedule that includes several contacts in a rotation, but just one contact on-call when the incident starts. The resolution path indicates the hierarchy of escalation plan > on-call schedule > contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPageResolutions(new ListPageResolutionsOperationRequest
    {
        XAmzTarget = XAmzTargetListPageResolutions.SsmContactsListPageResolutions,
    });
}
catch (ApiException<ListPageResolutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPageResolutionsOperationRequest](src/AmazonIncidentManager/Requests/Operations/ListPageResolutionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListPageResolutionsError](src/AmazonIncidentManager/Errors/ListPageResolutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPreviewRotationShifts(ListPreviewRotationShiftsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of shifts based on rotation configuration parameters. The Incident Manager primarily uses this operation to populate the Preview calendar. It is not typically run by end users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPreviewRotationShifts(new ListPreviewRotationShiftsOperationRequest
    {
        XAmzTarget = XAmzTargetListPreviewRotationShifts.SsmContactsListPreviewRotationShifts,
    });
}
catch (ApiException<ListPreviewRotationShiftsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPreviewRotationShiftsOperationRequest](src/AmazonIncidentManager/Requests/Operations/ListPreviewRotationShiftsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListPreviewRotationShiftsError](src/AmazonIncidentManager/Errors/ListPreviewRotationShiftsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRotationShifts(ListRotationShiftsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of shifts generated by an existing rotation in the system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRotationShifts(new ListRotationShiftsOperationRequest
    {
        XAmzTarget = XAmzTargetListRotationShifts.SsmContactsListRotationShifts,
    });
}
catch (ApiException<ListRotationShiftsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRotationShiftsOperationRequest](src/AmazonIncidentManager/Requests/Operations/ListRotationShiftsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListRotationShiftsError](src/AmazonIncidentManager/Errors/ListRotationShiftsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutContactPolicy(PutContactPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a resource policy to the specified contact or escalation plan. The resource policy is used to share the contact or escalation plan using Resource Access Manager (RAM). For more information about cross-account sharing, see Setting up cross-account functionality.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutContactPolicy(new PutContactPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutContactPolicy.SsmContactsPutContactPolicy,
    });
}
catch (ApiException<PutContactPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutContactPolicyOperationRequest](src/AmazonIncidentManager/Requests/Operations/PutContactPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[PutContactPolicyError](src/AmazonIncidentManager/Errors/PutContactPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SendActivationCode(SendActivationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends an activation code to a contact channel. The contact can use this code to activate the contact channel in the console or with the ActivateChannel operation. Incident Manager can't engage a contact channel until it has been activated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SendActivationCode(new SendActivationCodeOperationRequest
    {
        XAmzTarget = XAmzTargetSendActivationCode.SsmContactsSendActivationCode,
    });
}
catch (ApiException<SendActivationCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendActivationCodeOperationRequest](src/AmazonIncidentManager/Requests/Operations/SendActivationCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[SendActivationCodeError](src/AmazonIncidentManager/Errors/SendActivationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PageApi

> Source: [PageApi](src/AmazonIncidentManager/Api/PageApi.cs)

<details>
<summary><code>Task AcceptPage(AcceptPageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used to acknowledge an engagement to a contact channel during an incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PageApi.AcceptPage(new AcceptPageOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerPageApi.SsmContactsAcceptPage,
    });
}
catch (ApiException<AcceptPageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptPageOperationRequest](src/AmazonIncidentManager/Requests/PageApi/AcceptPageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[AcceptPageError](src/AmazonIncidentManager/Errors/AcceptPageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePage(DescribePageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists details of the engagement to a contact channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PageApi.DescribePage(new DescribePageOperationRequest
    {
        XAmzTarget = XAmzTargetDescribePage.SsmContactsDescribePage,
    });
}
catch (ApiException<DescribePageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePageOperationRequest](src/AmazonIncidentManager/Requests/PageApi/DescribePageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DescribePageError](src/AmazonIncidentManager/Errors/DescribePageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPagesByContact(ListPagesByContactOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the engagements to a contact's contact channels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PageApi.ListPagesByContact(new ListPagesByContactOperationRequest
    {
        XAmzTarget = XAmzTargetListPagesByContact.SsmContactsListPagesByContact,
    });
}
catch (ApiException<ListPagesByContactError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPagesByContactOperationRequest](src/AmazonIncidentManager/Requests/PageApi/ListPagesByContactOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListPagesByContactError](src/AmazonIncidentManager/Errors/ListPagesByContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPagesByEngagement(ListPagesByEngagementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the engagements to contact channels that occurred by engaging a contact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PageApi.ListPagesByEngagement(new ListPagesByEngagementOperationRequest
    {
        XAmzTarget = XAmzTargetListPagesByEngagement.SsmContactsListPagesByEngagement,
    });
}
catch (ApiException<ListPagesByEngagementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPagesByEngagementOperationRequest](src/AmazonIncidentManager/Requests/PageApi/ListPagesByEngagementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListPagesByEngagementError](src/AmazonIncidentManager/Errors/ListPagesByEngagementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Putresourcepolicy

> Source: [Putresourcepolicy](src/AmazonIncidentManager/Api/Putresourcepolicy.cs)

<details>
<summary><code>Task&lt;PutResourcePolicyOutput&gt; PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a resource policy to the specified response plan. The resource policy is used to share the response plan using Resource Access Manager (RAM). For more information about cross-account sharing, see Cross-Region and cross-account incident management.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Putresourcepolicy.PutResourcePolicy(new PutResourcePolicyOperationRequest());
    // TODO: Handle 'response' of type PutResourcePolicyOutput
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyOperationRequest](src/AmazonIncidentManager/Requests/Putresourcepolicy/PutResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutResourcePolicyOutput](src/AmazonIncidentManager/Models/PutResourcePolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonIncidentManager/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RotationApi

> Source: [RotationApi](src/AmazonIncidentManager/Api/RotationApi.cs)

<details>
<summary><code>Task CreateRotation(CreateRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rotation in an on-call schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationApi.CreateRotation(new CreateRotationOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerRotationApi.SsmContactsCreateRotation,
    });
}
catch (ApiException<CreateRotationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRotationOperationRequest](src/AmazonIncidentManager/Requests/RotationApi/CreateRotationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateRotationError](src/AmazonIncidentManager/Errors/CreateRotationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRotation(DeleteRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a rotation from the system. If a rotation belongs to more than one on-call schedule, this operation deletes it from all of them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationApi.DeleteRotation(new DeleteRotationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteRotation.SsmContactsDeleteRotation,
    });
}
catch (ApiException<DeleteRotationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRotationOperationRequest](src/AmazonIncidentManager/Requests/RotationApi/DeleteRotationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteRotationError](src/AmazonIncidentManager/Errors/DeleteRotationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRotation(GetRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an on-call rotation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationApi.GetRotation(new GetRotationOperationRequest
    {
        XAmzTarget = XAmzTargetGetRotation.SsmContactsGetRotation,
    });
}
catch (ApiException<GetRotationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRotationOperationRequest](src/AmazonIncidentManager/Requests/RotationApi/GetRotationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetRotationError](src/AmazonIncidentManager/Errors/GetRotationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRotations(ListRotationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of on-call rotations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationApi.ListRotations(new ListRotationsOperationRequest
    {
        XAmzTarget = XAmzTargetListRotations.SsmContactsListRotations,
    });
}
catch (ApiException<ListRotationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRotationsOperationRequest](src/AmazonIncidentManager/Requests/RotationApi/ListRotationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListRotationsError](src/AmazonIncidentManager/Errors/ListRotationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRotation(UpdateRotationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the information specified for an on-call rotation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationApi.UpdateRotation(new UpdateRotationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateRotation.SsmContactsUpdateRotation,
    });
}
catch (ApiException<UpdateRotationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRotationOperationRequest](src/AmazonIncidentManager/Requests/RotationApi/UpdateRotationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateRotationError](src/AmazonIncidentManager/Errors/UpdateRotationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RotationOverrideApi

> Source: [RotationOverrideApi](src/AmazonIncidentManager/Api/RotationOverrideApi.cs)

<details>
<summary><code>Task CreateRotationOverride(CreateRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an override for a rotation in an on-call schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationOverrideApi.CreateRotationOverride(new CreateRotationOverrideOperationRequest
    {
        XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerRotationOverrideApi.SsmContactsCreateRotationOverride,
    });
}
catch (ApiException<CreateRotationOverrideError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRotationOverrideOperationRequest](src/AmazonIncidentManager/Requests/RotationOverrideApi/CreateRotationOverrideOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[CreateRotationOverrideError](src/AmazonIncidentManager/Errors/CreateRotationOverrideError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRotationOverride(DeleteRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing override for an on-call rotation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationOverrideApi.DeleteRotationOverride(new DeleteRotationOverrideOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteRotationOverride.SsmContactsDeleteRotationOverride,
    });
}
catch (ApiException<DeleteRotationOverrideError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRotationOverrideOperationRequest](src/AmazonIncidentManager/Requests/RotationOverrideApi/DeleteRotationOverrideOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[DeleteRotationOverrideError](src/AmazonIncidentManager/Errors/DeleteRotationOverrideError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRotationOverride(GetRotationOverrideOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an override to an on-call rotation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationOverrideApi.GetRotationOverride(new GetRotationOverrideOperationRequest
    {
        XAmzTarget = XAmzTargetGetRotationOverride.SsmContactsGetRotationOverride,
    });
}
catch (ApiException<GetRotationOverrideError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRotationOverrideOperationRequest](src/AmazonIncidentManager/Requests/RotationOverrideApi/GetRotationOverrideOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[GetRotationOverrideError](src/AmazonIncidentManager/Errors/GetRotationOverrideError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRotationOverrides(ListRotationOverridesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of overrides currently specified for an on-call rotation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RotationOverrideApi.ListRotationOverrides(new ListRotationOverridesOperationRequest
    {
        XAmzTarget = XAmzTargetListRotationOverrides.SsmContactsListRotationOverrides,
    });
}
catch (ApiException<ListRotationOverridesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRotationOverridesOperationRequest](src/AmazonIncidentManager/Requests/RotationOverrideApi/ListRotationOverridesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListRotationOverridesError](src/AmazonIncidentManager/Errors/ListRotationOverridesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StartIncident

> Source: [StartIncident](src/AmazonIncidentManager/Api/StartIncident.cs)

<details>
<summary><code>Task&lt;StartIncidentOutput&gt; StartIncidentInvoke(StartIncidentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used to start an incident from CloudWatch alarms, EventBridge events, or manually.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StartIncident.StartIncidentInvoke(new StartIncidentOperationRequest());
    // TODO: Handle 'response' of type StartIncidentOutput
}
catch (ApiException<StartIncidentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartIncidentOperationRequest](src/AmazonIncidentManager/Requests/StartIncident/StartIncidentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartIncidentOutput](src/AmazonIncidentManager/Models/StartIncidentOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[StartIncidentError](src/AmazonIncidentManager/Errors/StartIncidentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIncidentManager/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are attached to the specified response plan or incident.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonIncidentManager/Requests/Tags/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIncidentManager/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIncidentManager/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApi(ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags of a contact, escalation plan, rotation, or on-call schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApi(
        new ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiRequest
        {
            XAmzTarget = XAmzTargetAwsSystemsManagerIncidentManagerTagsApi.SsmContactsListTagsForResource,
        });
}
catch (ApiException<ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiRequest](src/AmazonIncidentManager/Requests/Tags/ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiError](src/AmazonIncidentManager/Errors/ListTagsForResourceAwsSystemsManagerIncidentManagerTagsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a tag to a response plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIncidentManager/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIncidentManager/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIncidentManager/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIncidentManager/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateDeletionProtection

> Source: [UpdateDeletionProtection](src/AmazonIncidentManager/Api/UpdateDeletionProtection.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDeletionProtectionInvoke(UpdateDeletionProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update deletion protection to either allow or deny deletion of the final Region in a replication set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateDeletionProtection.UpdateDeletionProtectionInvoke(
        new UpdateDeletionProtectionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDeletionProtectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeletionProtectionOperationRequest](src/AmazonIncidentManager/Requests/UpdateDeletionProtection/UpdateDeletionProtectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateDeletionProtectionError](src/AmazonIncidentManager/Errors/UpdateDeletionProtectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateIncidentRecord

> Source: [UpdateIncidentRecord](src/AmazonIncidentManager/Api/UpdateIncidentRecord.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateIncidentRecordInvoke(UpdateIncidentRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the details of an incident record. You can use this operation to update an incident record from the defined chat channel. For more information about using actions in chat channels, see Interacting through chat.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateIncidentRecord.UpdateIncidentRecordInvoke(
        new UpdateIncidentRecordOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateIncidentRecordError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIncidentRecordOperationRequest](src/AmazonIncidentManager/Requests/UpdateIncidentRecord/UpdateIncidentRecordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateIncidentRecordError](src/AmazonIncidentManager/Errors/UpdateIncidentRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateRelatedItems

> Source: [UpdateRelatedItems](src/AmazonIncidentManager/Api/UpdateRelatedItems.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateRelatedItemsInvoke(UpdateRelatedItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add or remove related items from the related items tab of an incident record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateRelatedItems.UpdateRelatedItemsInvoke(new UpdateRelatedItemsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateRelatedItemsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRelatedItemsOperationRequest](src/AmazonIncidentManager/Requests/UpdateRelatedItems/UpdateRelatedItemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateRelatedItemsError](src/AmazonIncidentManager/Errors/UpdateRelatedItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateReplicationSet

> Source: [UpdateReplicationSet](src/AmazonIncidentManager/Api/UpdateReplicationSet.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateReplicationSetInvoke(UpdateReplicationSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add or delete Regions from your replication set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateReplicationSet.UpdateReplicationSetInvoke(
        new UpdateReplicationSetOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateReplicationSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateReplicationSetOperationRequest](src/AmazonIncidentManager/Requests/UpdateReplicationSet/UpdateReplicationSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateReplicationSetError](src/AmazonIncidentManager/Errors/UpdateReplicationSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateResponsePlan

> Source: [UpdateResponsePlan](src/AmazonIncidentManager/Api/UpdateResponsePlan.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateResponsePlanInvoke(UpdateResponsePlanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified response plan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateResponsePlan.UpdateResponsePlanInvoke(new UpdateResponsePlanOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateResponsePlanError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResponsePlanOperationRequest](src/AmazonIncidentManager/Requests/UpdateResponsePlan/UpdateResponsePlanOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateResponsePlanError](src/AmazonIncidentManager/Errors/UpdateResponsePlanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateTimelineEvent

> Source: [UpdateTimelineEvent](src/AmazonIncidentManager/Api/UpdateTimelineEvent.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTimelineEventInvoke(UpdateTimelineEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a timeline event. You can update events of type Custom Event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UpdateTimelineEvent.UpdateTimelineEventInvoke(
        new UpdateTimelineEventOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTimelineEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTimelineEventOperationRequest](src/AmazonIncidentManager/Requests/UpdateTimelineEvent/UpdateTimelineEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIncidentManager/Core/Exceptions/ApiException.cs)&lt;[UpdateTimelineEventError](src/AmazonIncidentManager/Errors/UpdateTimelineEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

