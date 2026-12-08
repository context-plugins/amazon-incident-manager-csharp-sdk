<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIncidentManager/Api/Operations.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateContactChannel(ActivateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ActivateContactChannelOperationRequest.cs` |
| `XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetAwsSystemsManagerIncidentManagerOperationsApi.cs` |
| `ActivateContactChannelError` | `src/AmazonIncidentManager/Errors/ActivateContactChannelError.cs` |

### BatchGetIncidentFindings

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetIncidentFindings(BatchGetIncidentFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetIncidentFindingsOutput`
- **Error**: `ApiException<BatchGetIncidentFindingsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetIncidentFindingsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/BatchGetIncidentFindingsOperationRequest.cs` |
| `BatchGetIncidentFindingsRequest` | `src/AmazonIncidentManager/Models/BatchGetIncidentFindingsRequest.cs` |
| `BatchGetIncidentFindingsOutput` | `src/AmazonIncidentManager/Models/BatchGetIncidentFindingsOutput.cs` |
| `BatchGetIncidentFindingsApiError` | `src/AmazonIncidentManager/Errors/BatchGetIncidentFindingsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

### DeactivateContactChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateContactChannel(DeactivateContactChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeactivateContactChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateContactChannelOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/DeactivateContactChannelOperationRequest.cs` |
| `XAmzTargetDeactivateContactChannel` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetDeactivateContactChannel.cs` |
| `DeactivateContactChannelError` | `src/AmazonIncidentManager/Errors/DeactivateContactChannelError.cs` |

### GetContactPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetContactPolicy(GetContactPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetContactPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContactPolicyOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/GetContactPolicyOperationRequest.cs` |
| `XAmzTargetGetContactPolicy` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetGetContactPolicy.cs` |
| `GetContactPolicyError` | `src/AmazonIncidentManager/Errors/GetContactPolicyError.cs` |

### ListIncidentFindings

- **Server group**: `DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIncidentFindings(ListIncidentFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListIncidentFindingsOutput`
- **Error**: `ApiException<ListIncidentFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIncidentFindingsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ListIncidentFindingsOperationRequest.cs` |
| `ListIncidentFindingsRequest` | `src/AmazonIncidentManager/Models/ListIncidentFindingsRequest.cs` |
| `ListIncidentFindingsOutput` | `src/AmazonIncidentManager/Models/ListIncidentFindingsOutput.cs` |
| `ListIncidentFindingsError` | `src/AmazonIncidentManager/Errors/ListIncidentFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIncidentManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIncidentManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIncidentManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIncidentManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIncidentManager/Models/InternalServerException.cs` |

### ListPageReceipts

- **Auth**: `options.Sigv4`
- **Signature**: `ListPageReceipts(ListPageReceiptsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPageReceiptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPageReceiptsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ListPageReceiptsOperationRequest.cs` |
| `XAmzTargetListPageReceipts` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListPageReceipts.cs` |
| `ListPageReceiptsError` | `src/AmazonIncidentManager/Errors/ListPageReceiptsError.cs` |

### ListPageResolutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPageResolutions(ListPageResolutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPageResolutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPageResolutionsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ListPageResolutionsOperationRequest.cs` |
| `XAmzTargetListPageResolutions` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListPageResolutions.cs` |
| `ListPageResolutionsError` | `src/AmazonIncidentManager/Errors/ListPageResolutionsError.cs` |

### ListPreviewRotationShifts

- **Auth**: `options.Sigv4`
- **Signature**: `ListPreviewRotationShifts(ListPreviewRotationShiftsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPreviewRotationShiftsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPreviewRotationShiftsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ListPreviewRotationShiftsOperationRequest.cs` |
| `XAmzTargetListPreviewRotationShifts` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListPreviewRotationShifts.cs` |
| `ListPreviewRotationShiftsError` | `src/AmazonIncidentManager/Errors/ListPreviewRotationShiftsError.cs` |

### ListRotationShifts

- **Auth**: `options.Sigv4`
- **Signature**: `ListRotationShifts(ListRotationShiftsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRotationShiftsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRotationShiftsOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/ListRotationShiftsOperationRequest.cs` |
| `XAmzTargetListRotationShifts` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetListRotationShifts.cs` |
| `ListRotationShiftsError` | `src/AmazonIncidentManager/Errors/ListRotationShiftsError.cs` |

### PutContactPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutContactPolicy(PutContactPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutContactPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutContactPolicyOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/PutContactPolicyOperationRequest.cs` |
| `XAmzTargetPutContactPolicy` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetPutContactPolicy.cs` |
| `PutContactPolicyError` | `src/AmazonIncidentManager/Errors/PutContactPolicyError.cs` |

### SendActivationCode

- **Auth**: `options.Sigv4`
- **Signature**: `SendActivationCode(SendActivationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SendActivationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendActivationCodeOperationRequest` | `src/AmazonIncidentManager/Requests/Operations/SendActivationCodeOperationRequest.cs` |
| `XAmzTargetSendActivationCode` | `src/AmazonIncidentManager/Models/Enums/XAmzTargetSendActivationCode.cs` |
| `SendActivationCodeError` | `src/AmazonIncidentManager/Errors/SendActivationCodeError.cs` |

