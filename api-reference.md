# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonInspectorClient](src/AmazonInspector/AmazonInspectorClient.cs)

## Accountpermissions

> Source: [Accountpermissions](src/AmazonInspector/Api/Accountpermissions.cs)

<details>
<summary><code>Task&lt;ListAccountPermissionsResponse&gt; ListAccountPermissions(ListAccountPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the permissions an account has to configure Amazon Inspector. If the account is a member account or standalone account with resources managed by an Organizations policy, the operation returns fewer permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accountpermissions.ListAccountPermissions(new ListAccountPermissionsRequest());
    // TODO: Handle 'response' of type ListAccountPermissionsResponse
}
catch (ApiException<ListAccountPermissionsError> ex)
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

<code>[ListAccountPermissionsRequest](src/AmazonInspector/Requests/Accountpermissions/ListAccountPermissionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountPermissionsResponse](src/AmazonInspector/Models/ListAccountPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListAccountPermissionsError](src/AmazonInspector/Errors/ListAccountPermissionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssessmentRunApi

> Source: [AssessmentRunApi](src/AmazonInspector/Api/AssessmentRunApi.cs)

<details>
<summary><code>Task DeleteAssessmentRun(DeleteAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the assessment run that is specified by the ARN of the assessment run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentRunApi.DeleteAssessmentRun(new DeleteAssessmentRunOperationRequest
    {
        XAmzTarget = XAmzTarget.InspectorServiceDeleteAssessmentRun,
    });
}
catch (ApiException<DeleteAssessmentRunError> ex)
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

<code>[DeleteAssessmentRunOperationRequest](src/AmazonInspector/Requests/AssessmentRunApi/DeleteAssessmentRunOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentRunError](src/AmazonInspector/Errors/DeleteAssessmentRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAssessmentRuns(DescribeAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the assessment runs that are specified by the ARNs of the assessment runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentRunApi.DescribeAssessmentRuns(new DescribeAssessmentRunsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAssessmentRuns.InspectorServiceDescribeAssessmentRuns,
    });
}
catch (ApiException<DescribeAssessmentRunsError> ex)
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

<code>[DescribeAssessmentRunsOperationRequest](src/AmazonInspector/Requests/AssessmentRunApi/DescribeAssessmentRunsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeAssessmentRunsError](src/AmazonInspector/Errors/DescribeAssessmentRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAssessmentRuns(ListAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the assessment runs that correspond to the assessment templates that are specified by the ARNs of the assessment templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentRunApi.ListAssessmentRuns(new ListAssessmentRunsOperationRequest
    {
        XAmzTarget = XAmzTargetListAssessmentRuns.InspectorServiceListAssessmentRuns,
    });
}
catch (ApiException<ListAssessmentRunsError> ex)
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

<code>[ListAssessmentRunsOperationRequest](src/AmazonInspector/Requests/AssessmentRunApi/ListAssessmentRunsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentRunsError](src/AmazonInspector/Errors/ListAssessmentRunsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartAssessmentRun(StartAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the assessment run specified by the ARN of the assessment template. For this API to function properly, you must not exceed the limit of running up to 500 concurrent agents per AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentRunApi.StartAssessmentRun(new StartAssessmentRunOperationRequest
    {
        XAmzTarget = XAmzTargetStartAssessmentRun.InspectorServiceStartAssessmentRun,
    });
}
catch (ApiException<StartAssessmentRunError> ex)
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

<code>[StartAssessmentRunOperationRequest](src/AmazonInspector/Requests/AssessmentRunApi/StartAssessmentRunOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StartAssessmentRunError](src/AmazonInspector/Errors/StartAssessmentRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopAssessmentRun(StopAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the assessment run that is specified by the ARN of the assessment run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentRunApi.StopAssessmentRun(new StopAssessmentRunOperationRequest
    {
        XAmzTarget = XAmzTargetStopAssessmentRun.InspectorServiceStopAssessmentRun,
    });
}
catch (ApiException<StopAssessmentRunError> ex)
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

<code>[StopAssessmentRunOperationRequest](src/AmazonInspector/Requests/AssessmentRunApi/StopAssessmentRunOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StopAssessmentRunError](src/AmazonInspector/Errors/StopAssessmentRunError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssessmentTargetApi

> Source: [AssessmentTargetApi](src/AmazonInspector/Api/AssessmentTargetApi.cs)

<details>
<summary><code>Task CreateAssessmentTarget(CreateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new assessment target using the ARN of the resource group that is generated by CreateResourceGroup. If resourceGroupArn is not specified, all EC2 instances in the current AWS account and region are included in the assessment target. If the service-linked role isn’t already registered, this action also creates and registers a service-linked role to grant Amazon Inspector access to AWS Services needed to perform security assessments. You can create up to 50 assessment targets per AWS account. You can run up to 500 concurrent agents per AWS account. For more information, see Amazon Inspector Assessment Targets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTargetApi.CreateAssessmentTarget(new CreateAssessmentTargetOperationRequest
    {
        XAmzTarget = XAmzTargetInspector2AssessmentTargetApi.InspectorServiceCreateAssessmentTarget,
    });
}
catch (ApiException<CreateAssessmentTargetError> ex)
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

<code>[CreateAssessmentTargetOperationRequest](src/AmazonInspector/Requests/AssessmentTargetApi/CreateAssessmentTargetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateAssessmentTargetError](src/AmazonInspector/Errors/CreateAssessmentTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAssessmentTarget(DeleteAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the assessment target that is specified by the ARN of the assessment target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTargetApi.DeleteAssessmentTarget(new DeleteAssessmentTargetOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAssessmentTarget.InspectorServiceDeleteAssessmentTarget,
    });
}
catch (ApiException<DeleteAssessmentTargetError> ex)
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

<code>[DeleteAssessmentTargetOperationRequest](src/AmazonInspector/Requests/AssessmentTargetApi/DeleteAssessmentTargetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentTargetError](src/AmazonInspector/Errors/DeleteAssessmentTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAssessmentTargets(DescribeAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the assessment targets that are specified by the ARNs of the assessment targets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTargetApi.DescribeAssessmentTargets(new DescribeAssessmentTargetsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAssessmentTargets.InspectorServiceDescribeAssessmentTargets,
    });
}
catch (ApiException<DescribeAssessmentTargetsError> ex)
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

<code>[DescribeAssessmentTargetsOperationRequest](src/AmazonInspector/Requests/AssessmentTargetApi/DescribeAssessmentTargetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeAssessmentTargetsError](src/AmazonInspector/Errors/DescribeAssessmentTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAssessmentTargets(ListAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the ARNs of the assessment targets within this AWS account. For more information about assessment targets, see Amazon Inspector Assessment Targets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTargetApi.ListAssessmentTargets(new ListAssessmentTargetsOperationRequest
    {
        XAmzTarget = XAmzTargetListAssessmentTargets.InspectorServiceListAssessmentTargets,
    });
}
catch (ApiException<ListAssessmentTargetsError> ex)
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

<code>[ListAssessmentTargetsOperationRequest](src/AmazonInspector/Requests/AssessmentTargetApi/ListAssessmentTargetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentTargetsError](src/AmazonInspector/Errors/ListAssessmentTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAssessmentTarget(UpdateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the assessment target that is specified by the ARN of the assessment target. If resourceGroupArn is not specified, all EC2 instances in the current AWS account and region are included in the assessment target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTargetApi.UpdateAssessmentTarget(new UpdateAssessmentTargetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAssessmentTarget.InspectorServiceUpdateAssessmentTarget,
    });
}
catch (ApiException<UpdateAssessmentTargetError> ex)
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

<code>[UpdateAssessmentTargetOperationRequest](src/AmazonInspector/Requests/AssessmentTargetApi/UpdateAssessmentTargetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentTargetError](src/AmazonInspector/Errors/UpdateAssessmentTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AssessmentTemplateApi

> Source: [AssessmentTemplateApi](src/AmazonInspector/Api/AssessmentTemplateApi.cs)

<details>
<summary><code>Task CreateAssessmentTemplate(CreateAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an assessment template for the assessment target that is specified by the ARN of the assessment target. If the service-linked role isn’t already registered, this action also creates and registers a service-linked role to grant Amazon Inspector access to AWS Services needed to perform security assessments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTemplateApi.CreateAssessmentTemplate(new CreateAssessmentTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetInspector2AssessmentTemplateApi.InspectorServiceCreateAssessmentTemplate,
    });
}
catch (ApiException<CreateAssessmentTemplateError> ex)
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

<code>[CreateAssessmentTemplateOperationRequest](src/AmazonInspector/Requests/AssessmentTemplateApi/CreateAssessmentTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateAssessmentTemplateError](src/AmazonInspector/Errors/CreateAssessmentTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAssessmentTemplate(DeleteAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the assessment template that is specified by the ARN of the assessment template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTemplateApi.DeleteAssessmentTemplate(new DeleteAssessmentTemplateOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAssessmentTemplate.InspectorServiceDeleteAssessmentTemplate,
    });
}
catch (ApiException<DeleteAssessmentTemplateError> ex)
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

<code>[DeleteAssessmentTemplateOperationRequest](src/AmazonInspector/Requests/AssessmentTemplateApi/DeleteAssessmentTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentTemplateError](src/AmazonInspector/Errors/DeleteAssessmentTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAssessmentTemplates(DescribeAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the assessment templates that are specified by the ARNs of the assessment templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTemplateApi.DescribeAssessmentTemplates(new DescribeAssessmentTemplatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAssessmentTemplates.InspectorServiceDescribeAssessmentTemplates,
    });
}
catch (ApiException<DescribeAssessmentTemplatesError> ex)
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

<code>[DescribeAssessmentTemplatesOperationRequest](src/AmazonInspector/Requests/AssessmentTemplateApi/DescribeAssessmentTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeAssessmentTemplatesError](src/AmazonInspector/Errors/DescribeAssessmentTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAssessmentTemplates(ListAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the assessment templates that correspond to the assessment targets that are specified by the ARNs of the assessment targets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AssessmentTemplateApi.ListAssessmentTemplates(new ListAssessmentTemplatesOperationRequest
    {
        XAmzTarget = XAmzTargetListAssessmentTemplates.InspectorServiceListAssessmentTemplates,
    });
}
catch (ApiException<ListAssessmentTemplatesError> ex)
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

<code>[ListAssessmentTemplatesOperationRequest](src/AmazonInspector/Requests/AssessmentTemplateApi/ListAssessmentTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentTemplatesError](src/AmazonInspector/Errors/ListAssessmentTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cis

> Source: [Cis](src/AmazonInspector/Api/Cis.cs)

<details>
<summary><code>Task&lt;CreateCisScanConfigurationResponse&gt; CreateCisScanConfiguration(CreateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a CIS scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.CreateCisScanConfiguration(new CreateCisScanConfigurationRequest
    {
        Body = new CisScanConfigurationCreateRequest
        {
            ScanName = "sample",
            SecurityLevel = SecurityLevelVariantLenxao.Level1,
            Schedule = new Schedule
            {
                Daily = new DailySchedule { StartTime = new Time { TimeOfDay = "12:34", Timezone = "UTC" } },
            },
            Targets = new CreateCisTargets
            {
                AccountIds = ["SELF"],
                TargetResourceTags = new Dictionary<string, JsonElement>(),
            },
        },
    });
    // TODO: Handle 'response' of type CreateCisScanConfigurationResponse
}
catch (ApiException<CreateCisScanConfigurationError> ex)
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

<code>[CreateCisScanConfigurationRequest](src/AmazonInspector/Requests/Cis/CreateCisScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCisScanConfigurationResponse](src/AmazonInspector/Models/CreateCisScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateCisScanConfigurationError](src/AmazonInspector/Errors/CreateCisScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCisScanConfigurationResponse&gt; DeleteCisScanConfiguration(DeleteCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a CIS scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.DeleteCisScanConfiguration(new DeleteCisScanConfigurationRequest
    {
        Body = new DeleteCisScanConfigurationResponse
        {
            ScanConfigurationArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-configuration/624b746d-e080-44ae-8c1d-48e653365a38",
        },
    });
    // TODO: Handle 'response' of type DeleteCisScanConfigurationResponse
}
catch (ApiException<DeleteCisScanConfigurationError> ex)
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

<code>[DeleteCisScanConfigurationRequest](src/AmazonInspector/Requests/Cis/DeleteCisScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCisScanConfigurationResponse](src/AmazonInspector/Models/DeleteCisScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteCisScanConfigurationError](src/AmazonInspector/Errors/DeleteCisScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCisScanReportResponse&gt; GetCisScanReport(GetCisScanReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a CIS scan report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.GetCisScanReport(new GetCisScanReportRequest
    {
        Body = new CisScanReportGetRequest
        {
            ScanArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-scan/624b746d-e080-44ae-8c1d-48e653365a38",
            ReportFormat = ReportFormat.Pdf,
        },
    });
    // TODO: Handle 'response' of type GetCisScanReportResponse
}
catch (ApiException<GetCisScanReportError> ex)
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

<code>[GetCisScanReportRequest](src/AmazonInspector/Requests/Cis/GetCisScanReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCisScanReportResponse](src/AmazonInspector/Models/GetCisScanReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetCisScanReportError](src/AmazonInspector/Errors/GetCisScanReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCisScanResultDetailsResponse&gt; GetCisScanResultDetails(GetCisScanResultDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves CIS scan result details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.GetCisScanResultDetails(new GetCisScanResultDetailsRequest
    {
        Body = new CisScanResultDetailsGetRequest
        {
            ScanArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-scan/624b746d-e080-44ae-8c1d-48e653365a38",
            TargetResourceId = "i-12341234",
            AccountId = "123412341234",
        },
    });
    // TODO: Handle 'response' of type GetCisScanResultDetailsResponse
}
catch (ApiException<GetCisScanResultDetailsError> ex)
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

<code>[GetCisScanResultDetailsRequest](src/AmazonInspector/Requests/Cis/GetCisScanResultDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCisScanResultDetailsResponse](src/AmazonInspector/Models/GetCisScanResultDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetCisScanResultDetailsError](src/AmazonInspector/Errors/GetCisScanResultDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCisScanConfigurationsResponse&gt; ListCisScanConfigurations(ListCisScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists CIS scan configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.ListCisScanConfigurations(new ListCisScanConfigurationsRequest
    {
        Body = new CisScanConfigurationListRequest(),
    });
    // TODO: Handle 'response' of type ListCisScanConfigurationsResponse
}
catch (ApiException<ListCisScanConfigurationsError> ex)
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

<code>[ListCisScanConfigurationsRequest](src/AmazonInspector/Requests/Cis/ListCisScanConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCisScanConfigurationsResponse](src/AmazonInspector/Models/ListCisScanConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCisScanConfigurationsError](src/AmazonInspector/Errors/ListCisScanConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCisScanResultsAggregatedByChecksResponse&gt; ListCisScanResultsAggregatedByChecks(ListCisScanResultsAggregatedByChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists scan results aggregated by checks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.ListCisScanResultsAggregatedByChecks(new ListCisScanResultsAggregatedByChecksRequest
    {
        Body = new CisScanResultCheckListRequest
        {
            ScanArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-scan/624b746d-e080-44ae-8c1d-48e653365a38",
        },
    });
    // TODO: Handle 'response' of type ListCisScanResultsAggregatedByChecksResponse
}
catch (ApiException<ListCisScanResultsAggregatedByChecksError> ex)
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

<code>[ListCisScanResultsAggregatedByChecksRequest](src/AmazonInspector/Requests/Cis/ListCisScanResultsAggregatedByChecksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCisScanResultsAggregatedByChecksResponse](src/AmazonInspector/Models/ListCisScanResultsAggregatedByChecksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCisScanResultsAggregatedByChecksError](src/AmazonInspector/Errors/ListCisScanResultsAggregatedByChecksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCisScanResultsAggregatedByTargetResourceResponse&gt; ListCisScanResultsAggregatedByTargetResource(ListCisScanResultsAggregatedByTargetResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists scan results aggregated by a target resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.ListCisScanResultsAggregatedByTargetResource(
        new ListCisScanResultsAggregatedByTargetResourceRequest
        {
            Body = new CisScanResultResourceListRequest
            {
                ScanArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-scan/624b746d-e080-44ae-8c1d-48e653365a38",
            },
        });
    // TODO: Handle 'response' of type ListCisScanResultsAggregatedByTargetResourceResponse
}
catch (ApiException<ListCisScanResultsAggregatedByTargetResourceError> ex)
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

<code>[ListCisScanResultsAggregatedByTargetResourceRequest](src/AmazonInspector/Requests/Cis/ListCisScanResultsAggregatedByTargetResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCisScanResultsAggregatedByTargetResourceResponse](src/AmazonInspector/Models/ListCisScanResultsAggregatedByTargetResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCisScanResultsAggregatedByTargetResourceError](src/AmazonInspector/Errors/ListCisScanResultsAggregatedByTargetResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCisScansResponse&gt; ListCisScans(ListCisScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a CIS scan list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.ListCisScans(new ListCisScansRequest { Body = new CisScanListRequest() });
    // TODO: Handle 'response' of type ListCisScansResponse
}
catch (ApiException<ListCisScansError> ex)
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

<code>[ListCisScansRequest](src/AmazonInspector/Requests/Cis/ListCisScansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCisScansResponse](src/AmazonInspector/Models/ListCisScansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCisScansError](src/AmazonInspector/Errors/ListCisScansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCisScanConfigurationResponse&gt; UpdateCisScanConfiguration(UpdateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a CIS scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cis.UpdateCisScanConfiguration(new UpdateCisScanConfigurationRequest
    {
        Body = new CisScanConfigurationUpdateRequest
        {
            ScanConfigurationArn = "arn:aws:inspector2:us-east-1:123412341234:owner/123412341234/cis-configuration/624b746d-e080-44ae-8c1d-48e653365a38",
            ScanName = "sample_new",
            SecurityLevel = SecurityLevelVariantLenxao.Level2,
            Schedule = new Schedule
            {
                Daily = new DailySchedule { StartTime = new Time { TimeOfDay = "12:56", Timezone = "UTC" } },
            },
            Targets = new UpdateCisTargets
            {
                AccountIds = ["SELF"],
                TargetResourceTags = new Dictionary<string, JsonElement>(),
            },
        },
    });
    // TODO: Handle 'response' of type UpdateCisScanConfigurationResponse
}
catch (ApiException<UpdateCisScanConfigurationError> ex)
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

<code>[UpdateCisScanConfigurationRequest](src/AmazonInspector/Requests/Cis/UpdateCisScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCisScanConfigurationResponse](src/AmazonInspector/Models/UpdateCisScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateCisScanConfigurationError](src/AmazonInspector/Errors/UpdateCisScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cissession

> Source: [Cissession](src/AmazonInspector/Api/Cissession.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendCisSessionHealth(SendCisSessionHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a CIS session health. This API is used by the Amazon Inspector SSM plugin to communicate with the Amazon Inspector service. The Amazon Inspector SSM plugin calls this API to start a CIS scan session for the scan ID supplied by the service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cissession.SendCisSessionHealth(new SendCisSessionHealthRequest
    {
        Body = new CissessionHealthSendRequest
        {
            ScanJobId = "624b746d-e080-44ae-8c1d-48e653365a38",
            SessionToken = "624b746d-e080-44ae-8c1d-48e653365a31",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SendCisSessionHealthError> ex)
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

<code>[SendCisSessionHealthRequest](src/AmazonInspector/Requests/Cissession/SendCisSessionHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[SendCisSessionHealthError](src/AmazonInspector/Errors/SendCisSessionHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendCisSessionTelemetry(SendCisSessionTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a CIS session telemetry. This API is used by the Amazon Inspector SSM plugin to communicate with the Amazon Inspector service. The Amazon Inspector SSM plugin calls this API to start a CIS scan session for the scan ID supplied by the service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cissession.SendCisSessionTelemetry(new SendCisSessionTelemetryRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SendCisSessionTelemetryError> ex)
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

<code>[SendCisSessionTelemetryRequest](src/AmazonInspector/Requests/Cissession/SendCisSessionTelemetryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[SendCisSessionTelemetryError](src/AmazonInspector/Errors/SendCisSessionTelemetryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartCisSession(StartCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a CIS session. This API is used by the Amazon Inspector SSM plugin to communicate with the Amazon Inspector service. The Amazon Inspector SSM plugin calls this API to start a CIS scan session for the scan ID supplied by the service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cissession.StartCisSession(new StartCisSessionRequest
    {
        Body = new CissessionStartRequest
        {
            ScanJobId = "624b746d-e080-44ae-8c1d-48e653365a38",
            Message = new StartCisSessionMessage { SessionToken = "624b746d-e080-44ae-8c1d-48e653365a31" },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartCisSessionError> ex)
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

<code>[StartCisSessionRequest](src/AmazonInspector/Requests/Cissession/StartCisSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StartCisSessionError](src/AmazonInspector/Errors/StartCisSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopCisSession(StopCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a CIS session. This API is used by the Amazon Inspector SSM plugin to communicate with the Amazon Inspector service. The Amazon Inspector SSM plugin calls this API to stop a CIS scan session for the scan ID supplied by the service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cissession.StopCisSession(new StopCisSessionRequest
    {
        Body = new CissessionStopRequest
        {
            ScanJobId = "624b746d-e080-44ae-8c1d-48e653365a38",
            SessionToken = "624b746d-e080-44ae-8c1d-48e653365a31",
            Message = new StopCisSessionMessage
            {
                Status = StatusStopCisSessionMessage.Failed,
                Reason = "Failure Reason",
                Progress = new StopCisMessageProgress
                {
                    TotalChecks = 10,
                    SuccessfulChecks = 5,
                    FailedChecks = 0,
                    NotEvaluatedChecks = 2,
                    UnknownChecks = 0,
                    NotApplicableChecks = 0,
                    InformationalChecks = 1,
                    ErrorChecks = 1,
                },
                ComputePlatform = new ComputePlatform { Vendor = "canonical", Product = "ubuntu", Version = "20.04" },
                BenchmarkVersion = "2.0.0",
                BenchmarkProfile = "xccdf_org.cisecurity.benchmarks_profile_Level_1",
            },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopCisSessionError> ex)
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

<code>[StopCisSessionRequest](src/AmazonInspector/Requests/Cissession/StopCisSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StopCisSessionError](src/AmazonInspector/Errors/StopCisSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Codesecurity

> Source: [Codesecurity](src/AmazonInspector/Api/Codesecurity.cs)

<details>
<summary><code>Task&lt;BatchAssociateCodeSecurityScanConfigurationResponse&gt; BatchAssociateCodeSecurityScanConfiguration(BatchAssociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates multiple code repositories with an Amazon Inspector code security scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.BatchAssociateCodeSecurityScanConfiguration(
        new BatchAssociateCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type BatchAssociateCodeSecurityScanConfigurationResponse
}
catch (ApiException<BatchAssociateCodeSecurityScanConfigurationError> ex)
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

<code>[BatchAssociateCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/BatchAssociateCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/BatchAssociateCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/BatchAssociateCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateCodeSecurityScanConfigurationResponse&gt; BatchDisassociateCodeSecurityScanConfiguration(BatchDisassociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates multiple code repositories from an Amazon Inspector code security scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.BatchDisassociateCodeSecurityScanConfiguration(
        new BatchDisassociateCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type BatchDisassociateCodeSecurityScanConfigurationResponse
}
catch (ApiException<BatchDisassociateCodeSecurityScanConfigurationError> ex)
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

<code>[BatchDisassociateCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/BatchDisassociateCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/BatchDisassociateCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/BatchDisassociateCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCodeSecurityIntegrationResponse&gt; CreateCodeSecurityIntegration(CreateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a code security integration with a source code repository provider. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.CreateCodeSecurityIntegration(new CreateCodeSecurityIntegrationRequest());
    // TODO: Handle 'response' of type CreateCodeSecurityIntegrationResponse
}
catch (ApiException<CreateCodeSecurityIntegrationError> ex)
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

<code>[CreateCodeSecurityIntegrationRequest](src/AmazonInspector/Requests/Codesecurity/CreateCodeSecurityIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCodeSecurityIntegrationResponse](src/AmazonInspector/Models/CreateCodeSecurityIntegrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateCodeSecurityIntegrationError](src/AmazonInspector/Errors/CreateCodeSecurityIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCodeSecurityScanConfigurationResponse&gt; CreateCodeSecurityScanConfiguration(CreateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scan configuration for code security scanning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.CreateCodeSecurityScanConfiguration(
        new CreateCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type CreateCodeSecurityScanConfigurationResponse
}
catch (ApiException<CreateCodeSecurityScanConfigurationError> ex)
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

<code>[CreateCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/CreateCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/CreateCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/CreateCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCodeSecurityIntegrationResponse&gt; DeleteCodeSecurityIntegration(DeleteCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a code security integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.DeleteCodeSecurityIntegration(new DeleteCodeSecurityIntegrationRequest());
    // TODO: Handle 'response' of type DeleteCodeSecurityIntegrationResponse
}
catch (ApiException<DeleteCodeSecurityIntegrationError> ex)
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

<code>[DeleteCodeSecurityIntegrationRequest](src/AmazonInspector/Requests/Codesecurity/DeleteCodeSecurityIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCodeSecurityIntegrationResponse](src/AmazonInspector/Models/DeleteCodeSecurityIntegrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteCodeSecurityIntegrationError](src/AmazonInspector/Errors/DeleteCodeSecurityIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCodeSecurityScanConfigurationResponse&gt; DeleteCodeSecurityScanConfiguration(DeleteCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a code security scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.DeleteCodeSecurityScanConfiguration(
        new DeleteCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type DeleteCodeSecurityScanConfigurationResponse
}
catch (ApiException<DeleteCodeSecurityScanConfigurationError> ex)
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

<code>[DeleteCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/DeleteCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/DeleteCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/DeleteCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCodeSecurityIntegrationResponse&gt; GetCodeSecurityIntegration(GetCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a code security integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.GetCodeSecurityIntegration(new GetCodeSecurityIntegrationRequest());
    // TODO: Handle 'response' of type GetCodeSecurityIntegrationResponse
}
catch (ApiException<GetCodeSecurityIntegrationError> ex)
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

<code>[GetCodeSecurityIntegrationRequest](src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCodeSecurityIntegrationResponse](src/AmazonInspector/Models/GetCodeSecurityIntegrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetCodeSecurityIntegrationError](src/AmazonInspector/Errors/GetCodeSecurityIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCodeSecurityScanResponse&gt; GetCodeSecurityScan(GetCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific code security scan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.GetCodeSecurityScan(new GetCodeSecurityScanRequest());
    // TODO: Handle 'response' of type GetCodeSecurityScanResponse
}
catch (ApiException<GetCodeSecurityScanError> ex)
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

<code>[GetCodeSecurityScanRequest](src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCodeSecurityScanResponse](src/AmazonInspector/Models/GetCodeSecurityScanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetCodeSecurityScanError](src/AmazonInspector/Errors/GetCodeSecurityScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCodeSecurityScanConfigurationResponse&gt; GetCodeSecurityScanConfiguration(GetCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a code security scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.GetCodeSecurityScanConfiguration(
        new GetCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type GetCodeSecurityScanConfigurationResponse
}
catch (ApiException<GetCodeSecurityScanConfigurationError> ex)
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

<code>[GetCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/GetCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/GetCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCodeSecurityIntegrationsResponse&gt; ListCodeSecurityIntegrations(ListCodeSecurityIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all code security integrations in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.ListCodeSecurityIntegrations(new ListCodeSecurityIntegrationsRequest());
    // TODO: Handle 'response' of type ListCodeSecurityIntegrationsResponse
}
catch (ApiException<ListCodeSecurityIntegrationsError> ex)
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

<code>[ListCodeSecurityIntegrationsRequest](src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityIntegrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCodeSecurityIntegrationsResponse](src/AmazonInspector/Models/ListCodeSecurityIntegrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCodeSecurityIntegrationsError](src/AmazonInspector/Errors/ListCodeSecurityIntegrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCodeSecurityScanConfigurationAssociationsResponse&gt; ListCodeSecurityScanConfigurationAssociations(ListCodeSecurityScanConfigurationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the associations between code repositories and Amazon Inspector code security scan configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.ListCodeSecurityScanConfigurationAssociations(
        new ListCodeSecurityScanConfigurationAssociationsRequest());
    // TODO: Handle 'response' of type ListCodeSecurityScanConfigurationAssociationsResponse
}
catch (ApiException<ListCodeSecurityScanConfigurationAssociationsError> ex)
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

<code>[ListCodeSecurityScanConfigurationAssociationsRequest](src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityScanConfigurationAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCodeSecurityScanConfigurationAssociationsResponse](src/AmazonInspector/Models/ListCodeSecurityScanConfigurationAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCodeSecurityScanConfigurationAssociationsError](src/AmazonInspector/Errors/ListCodeSecurityScanConfigurationAssociationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCodeSecurityScanConfigurationsResponse&gt; ListCodeSecurityScanConfigurations(ListCodeSecurityScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all code security scan configurations in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.ListCodeSecurityScanConfigurations(
        new ListCodeSecurityScanConfigurationsRequest());
    // TODO: Handle 'response' of type ListCodeSecurityScanConfigurationsResponse
}
catch (ApiException<ListCodeSecurityScanConfigurationsError> ex)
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

<code>[ListCodeSecurityScanConfigurationsRequest](src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityScanConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCodeSecurityScanConfigurationsResponse](src/AmazonInspector/Models/ListCodeSecurityScanConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCodeSecurityScanConfigurationsError](src/AmazonInspector/Errors/ListCodeSecurityScanConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCodeSecurityScanResponse&gt; StartCodeSecurityScan(StartCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a code security scan on a specified repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.StartCodeSecurityScan(new StartCodeSecurityScanRequest());
    // TODO: Handle 'response' of type StartCodeSecurityScanResponse
}
catch (ApiException<StartCodeSecurityScanError> ex)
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

<code>[StartCodeSecurityScanRequest](src/AmazonInspector/Requests/Codesecurity/StartCodeSecurityScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCodeSecurityScanResponse](src/AmazonInspector/Models/StartCodeSecurityScanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StartCodeSecurityScanError](src/AmazonInspector/Errors/StartCodeSecurityScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCodeSecurityIntegrationResponse&gt; UpdateCodeSecurityIntegration(UpdateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing code security integration. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.UpdateCodeSecurityIntegration(new UpdateCodeSecurityIntegrationRequest());
    // TODO: Handle 'response' of type UpdateCodeSecurityIntegrationResponse
}
catch (ApiException<UpdateCodeSecurityIntegrationError> ex)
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

<code>[UpdateCodeSecurityIntegrationRequest](src/AmazonInspector/Requests/Codesecurity/UpdateCodeSecurityIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCodeSecurityIntegrationResponse](src/AmazonInspector/Models/UpdateCodeSecurityIntegrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateCodeSecurityIntegrationError](src/AmazonInspector/Errors/UpdateCodeSecurityIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCodeSecurityScanConfigurationResponse&gt; UpdateCodeSecurityScanConfiguration(UpdateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing code security scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesecurity.UpdateCodeSecurityScanConfiguration(
        new UpdateCodeSecurityScanConfigurationRequest());
    // TODO: Handle 'response' of type UpdateCodeSecurityScanConfigurationResponse
}
catch (ApiException<UpdateCodeSecurityScanConfigurationError> ex)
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

<code>[UpdateCodeSecurityScanConfigurationRequest](src/AmazonInspector/Requests/Codesecurity/UpdateCodeSecurityScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCodeSecurityScanConfigurationResponse](src/AmazonInspector/Models/UpdateCodeSecurityScanConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateCodeSecurityScanConfigurationError](src/AmazonInspector/Errors/UpdateCodeSecurityScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Codesnippet

> Source: [Codesnippet](src/AmazonInspector/Api/Codesnippet.cs)

<details>
<summary><code>Task&lt;BatchGetCodeSnippetResponse&gt; BatchGetCodeSnippet(BatchGetCodeSnippetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves code snippets from findings that Amazon Inspector detected code vulnerabilities in.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Codesnippet.BatchGetCodeSnippet(new BatchGetCodeSnippetRequest());
    // TODO: Handle 'response' of type BatchGetCodeSnippetResponse
}
catch (ApiException<BatchGetCodeSnippetError> ex)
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

<code>[BatchGetCodeSnippetRequest](src/AmazonInspector/Requests/Codesnippet/BatchGetCodeSnippetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetCodeSnippetResponse](src/AmazonInspector/Models/BatchGetCodeSnippetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchGetCodeSnippetError](src/AmazonInspector/Errors/BatchGetCodeSnippetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConfigurationApi

> Source: [ConfigurationApi](src/AmazonInspector/Api/ConfigurationApi.cs)

<details>
<summary><code>Task&lt;GetConfigurationResponse&gt; GetConfiguration(GetConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves setting configurations for Amazon Inspector scans. If you specify an accountId, this operation returns the scan configuration for that member account. You must be the delegated administrator for the specified member account. If you do not specify an accountId, this operation returns your own scan configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.GetConfiguration(new GetConfigurationRequest());
    // TODO: Handle 'response' of type GetConfigurationResponse
}
catch (ApiException<GetConfigurationError> ex)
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

<code>[GetConfigurationRequest](src/AmazonInspector/Requests/ConfigurationApi/GetConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfigurationResponse](src/AmazonInspector/Models/GetConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetConfigurationError](src/AmazonInspector/Errors/GetConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateConfiguration(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the scan configuration for your Amazon Inspector account. If you don't specify an accountId, this operation updates the delegated administrator's configuration and propagates it to member accounts that have not been individually configured. If you specify an accountId, this operation updates that member account's configuration. Only the delegated administrator can specify an accountId; member accounts cannot call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationApi.UpdateConfiguration(new UpdateConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateConfigurationError> ex)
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

<code>[UpdateConfigurationRequest](src/AmazonInspector/Requests/ConfigurationApi/UpdateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateConfigurationError](src/AmazonInspector/Errors/UpdateConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConnectorApi

> Source: [ConnectorApi](src/AmazonInspector/Api/ConnectorApi.cs)

<details>
<summary><code>Task&lt;CreateConnectorResponse&gt; CreateConnector(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connector that links an external cloud provider to Amazon Inspector for vulnerability scanning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectorApi.CreateConnector(new CreateConnectorRequest
    {
        Body = new ConnectorCreateRequest
        {
            Name = "my-azure-connector",
            Description = "Azure subscription scanner",
            ProviderDetail = new ProviderDetailCreate
            {
                Azure = new AzureProviderDetailCreate
                {
                    AwsConfigConnectorArn = "arn:aws:config:us-east-1:123456789012:connector/azure/a7bc5463-04ce-4b52-901e-f26f7292a4a7/2fbed4bd-5b95-4947-a751-8defc76ecdae",
                    ScopeConfiguration = new AzureScopeConfigurationInput
                    {
                        VmScanning = new ScopeConfigurationInput
                        {
                            ScopeType = ScopeType.Subscription,
                            ScopeValues = ["552802f5-1492-4184-bbae-7291c9939b16"],
                        },
                    },
                    AzureRegions = ["eastus"],
                    AutoInstallVmScanner = true,
                },
            },
            Tags = new Dictionary<string, string> { ["env"] = "prod", ["owner"] = "security-team" },
        },
    });
    // TODO: Handle 'response' of type CreateConnectorResponse
}
catch (ApiException<CreateConnectorError> ex)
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

<code>[CreateConnectorRequest](src/AmazonInspector/Requests/ConnectorApi/CreateConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectorResponse](src/AmazonInspector/Models/CreateConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorError](src/AmazonInspector/Errors/CreateConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConnector(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a connector from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectorApi.DeleteConnector(new DeleteConnectorRequest
    {
        Body = new ConnectorDeleteRequest
        {
            ConnectorArn = "arn:aws:inspector2:us-east-1:123456789012:connector/6ccf8549-b52b-57ca-bf52-a2266da3c53a",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConnectorError> ex)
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

<code>[DeleteConnectorRequest](src/AmazonInspector/Requests/ConnectorApi/DeleteConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectorError](src/AmazonInspector/Errors/DeleteConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorsResponse&gt; ListConnectors(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists connectors in your account. Results are paginated. Use the nextToken parameter to retrieve the next page of results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectorApi.ListConnectors(new ListConnectorsRequest
    {
        Body = new ConnectorListRequest
        {
            MaxResults = 10,
            FilterCriteria = new ConnectorFilterCriteria
            {
                ConnectorType = [new ConnectorTypeFilter { Value = ValueInspector2ConnectorApi.CustomerManaged }],
                Provider = [new ProviderFilter()],
            },
        },
    });
    // TODO: Handle 'response' of type ListConnectorsResponse
}
catch (ApiException<ListConnectorsError> ex)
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

<code>[ListConnectorsRequest](src/AmazonInspector/Requests/ConnectorApi/ListConnectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorsResponse](src/AmazonInspector/Models/ListConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListConnectorsError](src/AmazonInspector/Errors/ListConnectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectorResponse&gt; UpdateConnector(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description or provider-specific configuration details of an existing connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConnectorApi.UpdateConnector(new UpdateConnectorRequest
    {
        Body = new ConnectorUpdateRequest
        {
            ConnectorArn = "arn:aws:inspector2:us-east-1:123456789012:connector/6ccf8549-b52b-57ca-bf52-a2266da3c53a",
            ProviderDetail = new ProviderDetailUpdate
            {
                Azure = new AzureProviderDetailUpdate { AzureRegions = ["eastus", "westus"] },
            },
        },
    });
    // TODO: Handle 'response' of type UpdateConnectorResponse
}
catch (ApiException<UpdateConnectorError> ex)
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

<code>[UpdateConnectorRequest](src/AmazonInspector/Requests/ConnectorApi/UpdateConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectorResponse](src/AmazonInspector/Models/UpdateConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorError](src/AmazonInspector/Errors/UpdateConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Coverage

> Source: [Coverage](src/AmazonInspector/Api/Coverage.cs)

<details>
<summary><code>Task&lt;ListCoverageResponse&gt; ListCoverage(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists coverage details for your environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coverage.ListCoverage(new ListCoverageRequest());
    // TODO: Handle 'response' of type ListCoverageResponse
}
catch (ApiException<ListCoverageError> ex)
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

<code>[ListCoverageRequest](src/AmazonInspector/Requests/Coverage/ListCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoverageResponse](src/AmazonInspector/Models/ListCoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCoverageError](src/AmazonInspector/Errors/ListCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoverageStatisticsResponse&gt; ListCoverageStatistics(ListCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon Inspector coverage statistics for your environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coverage.ListCoverageStatistics(new ListCoverageStatisticsRequest());
    // TODO: Handle 'response' of type ListCoverageStatisticsResponse
}
catch (ApiException<ListCoverageStatisticsError> ex)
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

<code>[ListCoverageStatisticsRequest](src/AmazonInspector/Requests/Coverage/ListCoverageStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoverageStatisticsResponse](src/AmazonInspector/Models/ListCoverageStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListCoverageStatisticsError](src/AmazonInspector/Errors/ListCoverageStatisticsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Delegatedadminaccounts

> Source: [Delegatedadminaccounts](src/AmazonInspector/Api/Delegatedadminaccounts.cs)

<details>
<summary><code>Task&lt;DisableDelegatedAdminAccountResponse&gt; DisableDelegatedAdminAccount(DisableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the Amazon Inspector delegated administrator for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegatedadminaccounts.DisableDelegatedAdminAccount(
        new DisableDelegatedAdminAccountRequest());
    // TODO: Handle 'response' of type DisableDelegatedAdminAccountResponse
}
catch (ApiException<DisableDelegatedAdminAccountError> ex)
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

<code>[DisableDelegatedAdminAccountRequest](src/AmazonInspector/Requests/Delegatedadminaccounts/DisableDelegatedAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisableDelegatedAdminAccountResponse](src/AmazonInspector/Models/DisableDelegatedAdminAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DisableDelegatedAdminAccountError](src/AmazonInspector/Errors/DisableDelegatedAdminAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EnableDelegatedAdminAccountResponse&gt; EnableDelegatedAdminAccount(EnableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the Amazon Inspector delegated administrator for your Organizations organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegatedadminaccounts.EnableDelegatedAdminAccount(
        new EnableDelegatedAdminAccountRequest());
    // TODO: Handle 'response' of type EnableDelegatedAdminAccountResponse
}
catch (ApiException<EnableDelegatedAdminAccountError> ex)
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

<code>[EnableDelegatedAdminAccountRequest](src/AmazonInspector/Requests/Delegatedadminaccounts/EnableDelegatedAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnableDelegatedAdminAccountResponse](src/AmazonInspector/Models/EnableDelegatedAdminAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[EnableDelegatedAdminAccountError](src/AmazonInspector/Errors/EnableDelegatedAdminAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDelegatedAdminAccountResponse&gt; GetDelegatedAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the Amazon Inspector delegated administrator for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegatedadminaccounts.GetDelegatedAdminAccount();
    // TODO: Handle 'response' of type GetDelegatedAdminAccountResponse
}
catch (ApiException<GetDelegatedAdminAccountError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDelegatedAdminAccountResponse](src/AmazonInspector/Models/GetDelegatedAdminAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetDelegatedAdminAccountError](src/AmazonInspector/Errors/GetDelegatedAdminAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDelegatedAdminAccountsResponse&gt; ListDelegatedAdminAccounts(ListDelegatedAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about the Amazon Inspector delegated administrator of your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegatedadminaccounts.ListDelegatedAdminAccounts(
        new ListDelegatedAdminAccountsRequest());
    // TODO: Handle 'response' of type ListDelegatedAdminAccountsResponse
}
catch (ApiException<ListDelegatedAdminAccountsError> ex)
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

<code>[ListDelegatedAdminAccountsRequest](src/AmazonInspector/Requests/Delegatedadminaccounts/ListDelegatedAdminAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDelegatedAdminAccountsResponse](src/AmazonInspector/Models/ListDelegatedAdminAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListDelegatedAdminAccountsError](src/AmazonInspector/Errors/ListDelegatedAdminAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Disable

> Source: [Disable](src/AmazonInspector/Api/Disable.cs)

<details>
<summary><code>Task&lt;DisableResponse&gt; DisableInvoke(DisableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables Amazon Inspector scans for one or more Amazon Web Services accounts. Disabling all scan types in an account disables the Amazon Inspector service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disable.DisableInvoke(new DisableOperationRequest());
    // TODO: Handle 'response' of type DisableResponse
}
catch (ApiException<DisableError> ex)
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

<code>[DisableOperationRequest](src/AmazonInspector/Requests/Disable/DisableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisableResponse](src/AmazonInspector/Models/DisableResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DisableError](src/AmazonInspector/Errors/DisableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ec2Deepinspectionconfiguration

> Source: [Ec2Deepinspectionconfiguration](src/AmazonInspector/Api/Ec2Deepinspectionconfiguration.cs)

<details>
<summary><code>Task&lt;GetEc2DeepInspectionConfigurationResponse&gt; GetEc2DeepInspectionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the activation status of Amazon Inspector deep inspection and custom paths associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ec2Deepinspectionconfiguration.GetEc2DeepInspectionConfiguration();
    // TODO: Handle 'response' of type GetEc2DeepInspectionConfigurationResponse
}
catch (ApiException<GetEc2DeepInspectionConfigurationError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEc2DeepInspectionConfigurationResponse](src/AmazonInspector/Models/GetEc2DeepInspectionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetEc2DeepInspectionConfigurationError](src/AmazonInspector/Errors/GetEc2DeepInspectionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEc2DeepInspectionConfigurationResponse&gt; UpdateEc2DeepInspectionConfiguration(UpdateEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates, deactivates Amazon Inspector deep inspection, or updates custom paths for your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ec2Deepinspectionconfiguration.UpdateEc2DeepInspectionConfiguration(
        new UpdateEc2DeepInspectionConfigurationRequest());
    // TODO: Handle 'response' of type UpdateEc2DeepInspectionConfigurationResponse
}
catch (ApiException<UpdateEc2DeepInspectionConfigurationError> ex)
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

<code>[UpdateEc2DeepInspectionConfigurationRequest](src/AmazonInspector/Requests/Ec2Deepinspectionconfiguration/UpdateEc2DeepInspectionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEc2DeepInspectionConfigurationResponse](src/AmazonInspector/Models/UpdateEc2DeepInspectionConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateEc2DeepInspectionConfigurationError](src/AmazonInspector/Errors/UpdateEc2DeepInspectionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateOrgEc2DeepInspectionConfiguration(UpdateOrgEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Amazon Inspector deep inspection custom paths for your organization. You must be an Amazon Inspector delegated administrator to use this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ec2Deepinspectionconfiguration.UpdateOrgEc2DeepInspectionConfiguration(
        new UpdateOrgEc2DeepInspectionConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateOrgEc2DeepInspectionConfigurationError> ex)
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

<code>[UpdateOrgEc2DeepInspectionConfigurationRequest](src/AmazonInspector/Requests/Ec2Deepinspectionconfiguration/UpdateOrgEc2DeepInspectionConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateOrgEc2DeepInspectionConfigurationError](src/AmazonInspector/Errors/UpdateOrgEc2DeepInspectionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ec2Deepinspectionstatus

> Source: [Ec2Deepinspectionstatus](src/AmazonInspector/Api/Ec2Deepinspectionstatus.cs)

<details>
<summary><code>Task&lt;BatchGetMemberEc2DeepInspectionStatusResponse&gt; BatchGetMemberEc2DeepInspectionStatus(BatchGetMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves Amazon Inspector deep inspection activation status of multiple member accounts within your organization. You must be the delegated administrator of an organization in Amazon Inspector to use this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ec2Deepinspectionstatus.BatchGetMemberEc2DeepInspectionStatus(
        new BatchGetMemberEc2DeepInspectionStatusRequest());
    // TODO: Handle 'response' of type BatchGetMemberEc2DeepInspectionStatusResponse
}
catch (ApiException<BatchGetMemberEc2DeepInspectionStatusError> ex)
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

<code>[BatchGetMemberEc2DeepInspectionStatusRequest](src/AmazonInspector/Requests/Ec2Deepinspectionstatus/BatchGetMemberEc2DeepInspectionStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetMemberEc2DeepInspectionStatusResponse](src/AmazonInspector/Models/BatchGetMemberEc2DeepInspectionStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchGetMemberEc2DeepInspectionStatusError](src/AmazonInspector/Errors/BatchGetMemberEc2DeepInspectionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchUpdateMemberEc2DeepInspectionStatusResponse&gt; BatchUpdateMemberEc2DeepInspectionStatus(BatchUpdateMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates or deactivates Amazon Inspector deep inspection for the provided member accounts in your organization. You must be the delegated administrator of an organization in Amazon Inspector to use this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ec2Deepinspectionstatus.BatchUpdateMemberEc2DeepInspectionStatus(
        new BatchUpdateMemberEc2DeepInspectionStatusRequest());
    // TODO: Handle 'response' of type BatchUpdateMemberEc2DeepInspectionStatusResponse
}
catch (ApiException<BatchUpdateMemberEc2DeepInspectionStatusError> ex)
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

<code>[BatchUpdateMemberEc2DeepInspectionStatusRequest](src/AmazonInspector/Requests/Ec2Deepinspectionstatus/BatchUpdateMemberEc2DeepInspectionStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpdateMemberEc2DeepInspectionStatusResponse](src/AmazonInspector/Models/BatchUpdateMemberEc2DeepInspectionStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateMemberEc2DeepInspectionStatusError](src/AmazonInspector/Errors/BatchUpdateMemberEc2DeepInspectionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Enable

> Source: [Enable](src/AmazonInspector/Api/Enable.cs)

<details>
<summary><code>Task&lt;EnableResponse&gt; EnableInvoke(EnableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables Amazon Inspector scans for one or more Amazon Web Services accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enable.EnableInvoke(new EnableOperationRequest());
    // TODO: Handle 'response' of type EnableResponse
}
catch (ApiException<EnableError> ex)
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

<code>[EnableOperationRequest](src/AmazonInspector/Requests/Enable/EnableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnableResponse](src/AmazonInspector/Models/EnableResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[EnableError](src/AmazonInspector/Errors/EnableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Encryptionkey

> Source: [Encryptionkey](src/AmazonInspector/Api/Encryptionkey.cs)

<details>
<summary><code>Task&lt;GetEncryptionKeyResponse&gt; GetEncryptionKey(GetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an encryption key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Encryptionkey.GetEncryptionKey(new GetEncryptionKeyRequest
    {
        ScanType = "some example string",
        ResourceType = "some example string",
    });
    // TODO: Handle 'response' of type GetEncryptionKeyResponse
}
catch (ApiException<GetEncryptionKeyError> ex)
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

<code>[GetEncryptionKeyRequest](src/AmazonInspector/Requests/Encryptionkey/GetEncryptionKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEncryptionKeyResponse](src/AmazonInspector/Models/GetEncryptionKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetEncryptionKeyError](src/AmazonInspector/Errors/GetEncryptionKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ResetEncryptionKey(ResetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets an encryption key. After the key is reset your resources will be encrypted by an Amazon Web Services owned key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Encryptionkey.ResetEncryptionKey(new ResetEncryptionKeyRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ResetEncryptionKeyError> ex)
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

<code>[ResetEncryptionKeyRequest](src/AmazonInspector/Requests/Encryptionkey/ResetEncryptionKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ResetEncryptionKeyError](src/AmazonInspector/Errors/ResetEncryptionKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateEncryptionKey(UpdateEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an encryption key. A ResourceNotFoundException means that an Amazon Web Services owned key is being used for encryption.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Encryptionkey.UpdateEncryptionKey(new UpdateEncryptionKeyRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateEncryptionKeyError> ex)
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

<code>[UpdateEncryptionKeyRequest](src/AmazonInspector/Requests/Encryptionkey/UpdateEncryptionKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateEncryptionKeyError](src/AmazonInspector/Errors/UpdateEncryptionKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Filters

> Source: [Filters](src/AmazonInspector/Api/Filters.cs)

<details>
<summary><code>Task&lt;CreateFilterResponse&gt; CreateFilter(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a filter resource using specified filter criteria. When the filter action is set to SUPPRESS this action creates a suppression rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.CreateFilter(new CreateFilterRequest());
    // TODO: Handle 'response' of type CreateFilterResponse
}
catch (ApiException<CreateFilterError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFilterRequest](src/AmazonInspector/Requests/Filters/CreateFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFilterResponse](src/AmazonInspector/Models/CreateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateFilterError](src/AmazonInspector/Errors/CreateFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFilterResponse&gt; DeleteFilter(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a filter resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.DeleteFilter(new DeleteFilterRequest());
    // TODO: Handle 'response' of type DeleteFilterResponse
}
catch (ApiException<DeleteFilterError> ex)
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

<code>[DeleteFilterRequest](src/AmazonInspector/Requests/Filters/DeleteFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFilterResponse](src/AmazonInspector/Models/DeleteFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DeleteFilterError](src/AmazonInspector/Errors/DeleteFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFiltersResponse&gt; ListFilters(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the filters associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.ListFilters(new ListFiltersRequest());
    // TODO: Handle 'response' of type ListFiltersResponse
}
catch (ApiException<ListFiltersError> ex)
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

<code>[ListFiltersRequest](src/AmazonInspector/Requests/Filters/ListFiltersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFiltersResponse](src/AmazonInspector/Models/ListFiltersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListFiltersError](src/AmazonInspector/Errors/ListFiltersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFilterResponse&gt; UpdateFilter(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specifies the action that is to be applied to the findings that match the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filters.UpdateFilter(new UpdateFilterRequest());
    // TODO: Handle 'response' of type UpdateFilterResponse
}
catch (ApiException<UpdateFilterError> ex)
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

<code>[UpdateFilterRequest](src/AmazonInspector/Requests/Filters/UpdateFilterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFilterResponse](src/AmazonInspector/Models/UpdateFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateFilterError](src/AmazonInspector/Errors/UpdateFilterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Findings

> Source: [Findings](src/AmazonInspector/Api/Findings.cs)

<details>
<summary><code>Task&lt;BatchGetFindingDetailsResponse&gt; BatchGetFindingDetails(BatchGetFindingDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets vulnerability details for findings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.BatchGetFindingDetails(new BatchGetFindingDetailsRequest
    {
        Body = new FindingsDetailsBatchGetRequest
        {
            FindingArns = [
                "arn:aws:inspector2:eu-west-1:123456789012:finding/78b88cc9aa1d78b6e14fde90d774dde7",
                "arn:aws:inspector2:eu-west-1:111111111111:finding/78b88cc9aa1d78b6e14fde90d874dde7",
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetFindingDetailsResponse
}
catch (ApiException<BatchGetFindingDetailsError> ex)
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

<code>[BatchGetFindingDetailsRequest](src/AmazonInspector/Requests/Findings/BatchGetFindingDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetFindingDetailsResponse](src/AmazonInspector/Models/BatchGetFindingDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchGetFindingDetailsError](src/AmazonInspector/Errors/BatchGetFindingDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFindings(DescribeFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the findings that are specified by the ARNs of the findings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Findings.DescribeFindings(new DescribeFindingsOperationRequest
    {
        XAmzTarget = XAmzTargetInspector2FindingsApi.InspectorServiceDescribeFindings,
    });
}
catch (ApiException<DescribeFindingsError> ex)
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

<code>[DescribeFindingsOperationRequest](src/AmazonInspector/Requests/Findings/DescribeFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeFindingsError](src/AmazonInspector/Errors/DescribeFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsReportStatusResponse&gt; GetFindingsReportStatus(GetFindingsReportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of a findings report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.GetFindingsReportStatus(new GetFindingsReportStatusRequest());
    // TODO: Handle 'response' of type GetFindingsReportStatusResponse
}
catch (ApiException<GetFindingsReportStatusError> ex)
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

<code>[GetFindingsReportStatusRequest](src/AmazonInspector/Requests/Findings/GetFindingsReportStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsReportStatusResponse](src/AmazonInspector/Models/GetFindingsReportStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetFindingsReportStatusError](src/AmazonInspector/Errors/GetFindingsReportStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingAggregationsResponse&gt; ListFindingAggregations(ListFindingAggregationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists aggregated finding data for your environment based on specific criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.ListFindingAggregations(new ListFindingAggregationsRequest());
    // TODO: Handle 'response' of type ListFindingAggregationsResponse
}
catch (ApiException<ListFindingAggregationsError> ex)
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

<code>[ListFindingAggregationsRequest](src/AmazonInspector/Requests/Findings/ListFindingAggregationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingAggregationsResponse](src/AmazonInspector/Models/ListFindingAggregationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListFindingAggregationsError](src/AmazonInspector/Errors/ListFindingAggregationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFindingsResponse&gt; ListFindings(ListFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists findings for your environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Findings.ListFindings(new ListFindingsOperationRequest());
    // TODO: Handle 'response' of type ListFindingsResponse
}
catch (ApiException<ListFindingsError> ex)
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

<code>[ListFindingsOperationRequest](src/AmazonInspector/Requests/Findings/ListFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFindingsResponse](src/AmazonInspector/Models/ListFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListFindingsError](src/AmazonInspector/Errors/ListFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListFindingsInspector2FindingsApi(ListFindingsInspector2FindingsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists findings that are generated by the assessment runs that are specified by the ARNs of the assessment runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Findings.ListFindingsInspector2FindingsApi(new ListFindingsInspector2FindingsApiRequest
    {
        XAmzTarget = XAmzTargetListFindings.InspectorServiceListFindings,
    });
}
catch (ApiException<ListFindingsInspector2FindingsApiError> ex)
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

<code>[ListFindingsInspector2FindingsApiRequest](src/AmazonInspector/Requests/Findings/ListFindingsInspector2FindingsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListFindingsInspector2FindingsApiError](src/AmazonInspector/Errors/ListFindingsInspector2FindingsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FreetrialinfoApi

> Source: [FreetrialinfoApi](src/AmazonInspector/Api/FreetrialinfoApi.cs)

<details>
<summary><code>Task&lt;BatchGetFreeTrialInfoResponse&gt; BatchGetFreeTrialInfo(BatchGetFreeTrialInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets free trial status for multiple Amazon Web Services accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FreetrialinfoApi.BatchGetFreeTrialInfo(new BatchGetFreeTrialInfoRequest());
    // TODO: Handle 'response' of type BatchGetFreeTrialInfoResponse
}
catch (ApiException<BatchGetFreeTrialInfoError> ex)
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

<code>[BatchGetFreeTrialInfoRequest](src/AmazonInspector/Requests/FreetrialinfoApi/BatchGetFreeTrialInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetFreeTrialInfoResponse](src/AmazonInspector/Models/BatchGetFreeTrialInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchGetFreeTrialInfoError](src/AmazonInspector/Errors/BatchGetFreeTrialInfoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Members

> Source: [Members](src/AmazonInspector/Api/Members.cs)

<details>
<summary><code>Task&lt;AssociateMemberResponse&gt; AssociateMember(AssociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an Amazon Web Services account with an Amazon Inspector delegated administrator. An HTTP 200 response indicates the association was successfully started, but doesn’t indicate whether it was completed. You can check if the association completed by using ListMembers for multiple accounts or GetMembers for a single account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.AssociateMember(new AssociateMemberRequest());
    // TODO: Handle 'response' of type AssociateMemberResponse
}
catch (ApiException<AssociateMemberError> ex)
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

<code>[AssociateMemberRequest](src/AmazonInspector/Requests/Members/AssociateMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateMemberResponse](src/AmazonInspector/Models/AssociateMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[AssociateMemberError](src/AmazonInspector/Errors/AssociateMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateMemberResponse&gt; DisassociateMember(DisassociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a member account from an Amazon Inspector delegated administrator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DisassociateMember(new DisassociateMemberRequest());
    // TODO: Handle 'response' of type DisassociateMemberResponse
}
catch (ApiException<DisassociateMemberError> ex)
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

<code>[DisassociateMemberRequest](src/AmazonInspector/Requests/Members/DisassociateMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateMemberResponse](src/AmazonInspector/Models/DisassociateMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DisassociateMemberError](src/AmazonInspector/Errors/DisassociateMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemberResponse&gt; GetMember(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets member information for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.GetMember(new GetMemberRequest());
    // TODO: Handle 'response' of type GetMemberResponse
}
catch (ApiException<GetMemberError> ex)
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

<code>[GetMemberRequest](src/AmazonInspector/Requests/Members/GetMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemberResponse](src/AmazonInspector/Models/GetMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetMemberError](src/AmazonInspector/Errors/GetMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembersResponse&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List members associated with the Amazon Inspector delegated administrator for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListMembers(new ListMembersRequest());
    // TODO: Handle 'response' of type ListMembersResponse
}
catch (ApiException<ListMembersError> ex)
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

<code>[ListMembersRequest](src/AmazonInspector/Requests/Members/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembersResponse](src/AmazonInspector/Models/ListMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/AmazonInspector/Errors/ListMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ondemand

> Source: [Ondemand](src/AmazonInspector/Api/Ondemand.cs)

<details>
<summary><code>Task&lt;GetOnDemandScanStatusResponse&gt; GetOnDemandScanStatus(GetOnDemandScanStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status of a specific on-demand scan for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ondemand.GetOnDemandScanStatus(new GetOnDemandScanStatusRequest());
    // TODO: Handle 'response' of type GetOnDemandScanStatusResponse
}
catch (ApiException<GetOnDemandScanStatusError> ex)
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

<code>[GetOnDemandScanStatusRequest](src/AmazonInspector/Requests/Ondemand/GetOnDemandScanStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOnDemandScanStatusResponse](src/AmazonInspector/Models/GetOnDemandScanStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetOnDemandScanStatusError](src/AmazonInspector/Errors/GetOnDemandScanStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOnDemandScansResponse&gt; ListOnDemandScans(ListOnDemandScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the on-demand scans for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ondemand.ListOnDemandScans(new ListOnDemandScansRequest());
    // TODO: Handle 'response' of type ListOnDemandScansResponse
}
catch (ApiException<ListOnDemandScansError> ex)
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

<code>[ListOnDemandScansRequest](src/AmazonInspector/Requests/Ondemand/ListOnDemandScansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOnDemandScansResponse](src/AmazonInspector/Models/ListOnDemandScansResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListOnDemandScansError](src/AmazonInspector/Errors/ListOnDemandScansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartOnDemandScanResponse&gt; StartOnDemandScan(StartOnDemandScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an on-demand scan of the specified resource, such as an Amazon Machine Image (AMI).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ondemand.StartOnDemandScan(new StartOnDemandScanRequest());
    // TODO: Handle 'response' of type StartOnDemandScanResponse
}
catch (ApiException<StartOnDemandScanError> ex)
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

<code>[StartOnDemandScanRequest](src/AmazonInspector/Requests/Ondemand/StartOnDemandScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartOnDemandScanResponse](src/AmazonInspector/Models/StartOnDemandScanResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[StartOnDemandScanError](src/AmazonInspector/Errors/StartOnDemandScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonInspector/Api/Operations.cs)

<details>
<summary><code>Task AddAttributesToFindings(AddAttributesToFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns attributes (key and value pairs) to the findings that are specified by the ARNs of the findings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddAttributesToFindings(new AddAttributesToFindingsOperationRequest
    {
        XAmzTarget = XAmzTargetAddAttributesToFindings.InspectorServiceAddAttributesToFindings,
    });
}
catch (ApiException<AddAttributesToFindingsError> ex)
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

<code>[AddAttributesToFindingsOperationRequest](src/AmazonInspector/Requests/Operations/AddAttributesToFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[AddAttributesToFindingsError](src/AmazonInspector/Errors/AddAttributesToFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateExclusionsPreview(CreateExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the generation of an exclusions preview for the specified assessment template. The exclusions preview lists the potential exclusions (ExclusionPreview) that Inspector can detect before it runs the assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateExclusionsPreview(new CreateExclusionsPreviewOperationRequest
    {
        XAmzTarget = XAmzTargetCreateExclusionsPreview.InspectorServiceCreateExclusionsPreview,
    });
}
catch (ApiException<CreateExclusionsPreviewError> ex)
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

<code>[CreateExclusionsPreviewOperationRequest](src/AmazonInspector/Requests/Operations/CreateExclusionsPreviewOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateExclusionsPreviewError](src/AmazonInspector/Errors/CreateExclusionsPreviewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateResourceGroup(CreateResourceGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a resource group using the specified set of tags (key and value pairs) that are used to select the EC2 instances to be included in an Amazon Inspector assessment target. The created resource group is then used to create an Amazon Inspector assessment target. For more information, see CreateAssessmentTarget.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CreateResourceGroup(new CreateResourceGroupOperationRequest
    {
        XAmzTarget = XAmzTargetCreateResourceGroup.InspectorServiceCreateResourceGroup,
    });
}
catch (ApiException<CreateResourceGroupError> ex)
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

<code>[CreateResourceGroupOperationRequest](src/AmazonInspector/Requests/Operations/CreateResourceGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateResourceGroupError](src/AmazonInspector/Errors/CreateResourceGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCrossAccountAccessRole(DescribeCrossAccountAccessRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the IAM role that enables Amazon Inspector to access your AWS account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeCrossAccountAccessRole(new DescribeCrossAccountAccessRoleRequest
    {
        XAmzTarget = XAmzTargetDescribeCrossAccountAccessRole.InspectorServiceDescribeCrossAccountAccessRole,
    });
}
catch (ApiException<DescribeCrossAccountAccessRoleError> ex)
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

<code>[DescribeCrossAccountAccessRoleRequest](src/AmazonInspector/Requests/Operations/DescribeCrossAccountAccessRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeCrossAccountAccessRoleError](src/AmazonInspector/Errors/DescribeCrossAccountAccessRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExclusions(DescribeExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the exclusions that are specified by the exclusions' ARNs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeExclusions(new DescribeExclusionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeExclusions.InspectorServiceDescribeExclusions,
    });
}
catch (ApiException<DescribeExclusionsError> ex)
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

<code>[DescribeExclusionsOperationRequest](src/AmazonInspector/Requests/Operations/DescribeExclusionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeExclusionsError](src/AmazonInspector/Errors/DescribeExclusionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeResourceGroups(DescribeResourceGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the resource groups that are specified by the ARNs of the resource groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeResourceGroups(new DescribeResourceGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeResourceGroups.InspectorServiceDescribeResourceGroups,
    });
}
catch (ApiException<DescribeResourceGroupsError> ex)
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

<code>[DescribeResourceGroupsOperationRequest](src/AmazonInspector/Requests/Operations/DescribeResourceGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeResourceGroupsError](src/AmazonInspector/Errors/DescribeResourceGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRulesPackages(DescribeRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the rules packages that are specified by the ARNs of the rules packages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeRulesPackages(new DescribeRulesPackagesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRulesPackages.InspectorServiceDescribeRulesPackages,
    });
}
catch (ApiException<DescribeRulesPackagesError> ex)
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

<code>[DescribeRulesPackagesOperationRequest](src/AmazonInspector/Requests/Operations/DescribeRulesPackagesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeRulesPackagesError](src/AmazonInspector/Errors/DescribeRulesPackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAssessmentReport(GetAssessmentReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Produces an assessment report that includes detailed and comprehensive results of a specified assessment run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAssessmentReport(new GetAssessmentReportOperationRequest
    {
        XAmzTarget = XAmzTargetGetAssessmentReport.InspectorServiceGetAssessmentReport,
    });
}
catch (ApiException<GetAssessmentReportError> ex)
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

<code>[GetAssessmentReportOperationRequest](src/AmazonInspector/Requests/Operations/GetAssessmentReportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetAssessmentReportError](src/AmazonInspector/Errors/GetAssessmentReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClustersForImageResponse&gt; GetClustersForImage(GetClustersForImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of clusters and metadata associated with an image.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetClustersForImage(new GetClustersForImageRequest());
    // TODO: Handle 'response' of type GetClustersForImageResponse
}
catch (ApiException<GetClustersForImageError> ex)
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

<code>[GetClustersForImageRequest](src/AmazonInspector/Requests/Operations/GetClustersForImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClustersForImageResponse](src/AmazonInspector/Models/GetClustersForImageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetClustersForImageError](src/AmazonInspector/Errors/GetClustersForImageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetExclusionsPreview(GetExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the exclusions preview (a list of ExclusionPreview objects) specified by the preview token. You can obtain the preview token by running the CreateExclusionsPreview API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetExclusionsPreview(new GetExclusionsPreviewOperationRequest
    {
        XAmzTarget = XAmzTargetGetExclusionsPreview.InspectorServiceGetExclusionsPreview,
    });
}
catch (ApiException<GetExclusionsPreviewError> ex)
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

<code>[GetExclusionsPreviewOperationRequest](src/AmazonInspector/Requests/Operations/GetExclusionsPreviewOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetExclusionsPreviewError](src/AmazonInspector/Errors/GetExclusionsPreviewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTelemetryMetadata(GetTelemetryMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Information about the data that is collected for the specified assessment run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTelemetryMetadata(new GetTelemetryMetadataOperationRequest
    {
        XAmzTarget = XAmzTargetGetTelemetryMetadata.InspectorServiceGetTelemetryMetadata,
    });
}
catch (ApiException<GetTelemetryMetadataError> ex)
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

<code>[GetTelemetryMetadataOperationRequest](src/AmazonInspector/Requests/Operations/GetTelemetryMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetTelemetryMetadataError](src/AmazonInspector/Errors/GetTelemetryMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAssessmentRunAgents(ListAssessmentRunAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the agents of the assessment runs that are specified by the ARNs of the assessment runs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAssessmentRunAgents(new ListAssessmentRunAgentsOperationRequest
    {
        XAmzTarget = XAmzTargetListAssessmentRunAgents.InspectorServiceListAssessmentRunAgents,
    });
}
catch (ApiException<ListAssessmentRunAgentsError> ex)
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

<code>[ListAssessmentRunAgentsOperationRequest](src/AmazonInspector/Requests/Operations/ListAssessmentRunAgentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentRunAgentsError](src/AmazonInspector/Errors/ListAssessmentRunAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorScanConfigurationsResponse&gt; ListConnectorScanConfigurations(ListConnectorScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists scan configurations for Amazon Web Services Config connectors. Results are paginated. Use the nextToken parameter to retrieve the next page of results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListConnectorScanConfigurations(new ListConnectorScanConfigurationsRequest
    {
        Body = new ConnectorscanconfigurationsListRequest
        {
            AwsConfigConnectorArns = [
                "arn:aws:config:us-east-1:123456789012:connector/azure/a7bc5463-04ce-4b52-901e-f26f7292a4a7/2fbed4bd-5b95-4947-a751-8defc76ecdae",
            ],
            MaxResults = 10,
        },
    });
    // TODO: Handle 'response' of type ListConnectorScanConfigurationsResponse
}
catch (ApiException<ListConnectorScanConfigurationsError> ex)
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

<code>[ListConnectorScanConfigurationsRequest](src/AmazonInspector/Requests/Operations/ListConnectorScanConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorScanConfigurationsResponse](src/AmazonInspector/Models/ListConnectorScanConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListConnectorScanConfigurationsError](src/AmazonInspector/Errors/ListConnectorScanConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEventSubscriptions(ListEventSubscriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the event subscriptions for the assessment template that is specified by the ARN of the assessment template. For more information, see SubscribeToEvent and UnsubscribeFromEvent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEventSubscriptions(new ListEventSubscriptionsOperationRequest
    {
        XAmzTarget = XAmzTargetListEventSubscriptions.InspectorServiceListEventSubscriptions,
    });
}
catch (ApiException<ListEventSubscriptionsError> ex)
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

<code>[ListEventSubscriptionsOperationRequest](src/AmazonInspector/Requests/Operations/ListEventSubscriptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListEventSubscriptionsError](src/AmazonInspector/Errors/ListEventSubscriptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExclusions(ListExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List exclusions that are generated by the assessment run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListExclusions(new ListExclusionsOperationRequest
    {
        XAmzTarget = XAmzTargetListExclusions.InspectorServiceListExclusions,
    });
}
catch (ApiException<ListExclusionsError> ex)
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

<code>[ListExclusionsOperationRequest](src/AmazonInspector/Requests/Operations/ListExclusionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListExclusionsError](src/AmazonInspector/Errors/ListExclusionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRulesPackages(ListRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all available Amazon Inspector rules packages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRulesPackages(new ListRulesPackagesOperationRequest
    {
        XAmzTarget = XAmzTargetListRulesPackages.InspectorServiceListRulesPackages,
    });
}
catch (ApiException<ListRulesPackagesError> ex)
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

<code>[ListRulesPackagesOperationRequest](src/AmazonInspector/Requests/Operations/ListRulesPackagesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListRulesPackagesError](src/AmazonInspector/Errors/ListRulesPackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PreviewAgents(PreviewAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Previews the agents installed on the EC2 instances that are part of the specified assessment target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PreviewAgents(new PreviewAgentsOperationRequest
    {
        XAmzTarget = XAmzTargetInspector2OperationsApi.InspectorServicePreviewAgents,
    });
}
catch (ApiException<PreviewAgentsError> ex)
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

<code>[PreviewAgentsOperationRequest](src/AmazonInspector/Requests/Operations/PreviewAgentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[PreviewAgentsError](src/AmazonInspector/Errors/PreviewAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterCrossAccountAccessRole(RegisterCrossAccountAccessRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers the IAM role that grants Amazon Inspector access to AWS Services needed to perform security assessments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RegisterCrossAccountAccessRole(new RegisterCrossAccountAccessRoleOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterCrossAccountAccessRole.InspectorServiceRegisterCrossAccountAccessRole,
    });
}
catch (ApiException<RegisterCrossAccountAccessRoleError> ex)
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

<code>[RegisterCrossAccountAccessRoleOperationRequest](src/AmazonInspector/Requests/Operations/RegisterCrossAccountAccessRoleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[RegisterCrossAccountAccessRoleError](src/AmazonInspector/Errors/RegisterCrossAccountAccessRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAttributesFromFindings(RemoveAttributesFromFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes entire attributes (key and value pairs) from the findings that are specified by the ARNs of the findings where an attribute with the specified key exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveAttributesFromFindings(new RemoveAttributesFromFindingsOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveAttributesFromFindings.InspectorServiceRemoveAttributesFromFindings,
    });
}
catch (ApiException<RemoveAttributesFromFindingsError> ex)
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

<code>[RemoveAttributesFromFindingsOperationRequest](src/AmazonInspector/Requests/Operations/RemoveAttributesFromFindingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[RemoveAttributesFromFindingsError](src/AmazonInspector/Errors/RemoveAttributesFromFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScanSbomResponse&gt; ScanSbom(ScanSbomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Scans a provided CycloneDX 1.5 SBOM and reports on any vulnerabilities discovered in that SBOM. You can generate compatible SBOMs for your resources using the Amazon Inspector SBOM generator. The output of this action reports NVD and CVSS scores when NVD and CVSS scores are available. Because the output reports both scores, you might notice a discrepency between them. However, you can triage the severity of either score depending on the vendor of your choosing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ScanSbom(new ScanSbomOperationRequest
    {
        Body = new ScanSbomRequest
        {
            Sbom = new Dictionary<string, JsonElement>(),
            OutputFormat = OutputFormat.CycloneDx15,
        },
    });
    // TODO: Handle 'response' of type ScanSbomResponse
}
catch (ApiException<ScanSbomError> ex)
{
    if (ex.Error.TryGetInspectorScanValidationException(out var error))
    {
        // TODO: Handle 'error' of type InspectorScanValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ScanSbomOperationRequest](src/AmazonInspector/Requests/Operations/ScanSbomOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScanSbomResponse](src/AmazonInspector/Models/ScanSbomResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ScanSbomError](src/AmazonInspector/Errors/ScanSbomError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubscribeToEvent(SubscribeToEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the process of sending Amazon Simple Notification Service (SNS) notifications about a specified event to a specified SNS topic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SubscribeToEvent(new SubscribeToEventOperationRequest
    {
        XAmzTarget = XAmzTargetSubscribeToEvent.InspectorServiceSubscribeToEvent,
    });
}
catch (ApiException<SubscribeToEventError> ex)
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

<code>[SubscribeToEventOperationRequest](src/AmazonInspector/Requests/Operations/SubscribeToEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[SubscribeToEventError](src/AmazonInspector/Errors/SubscribeToEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnsubscribeFromEvent(UnsubscribeFromEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the process of sending Amazon Simple Notification Service (SNS) notifications about a specified event to a specified SNS topic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UnsubscribeFromEvent(new UnsubscribeFromEventOperationRequest
    {
        XAmzTarget = XAmzTargetUnsubscribeFromEvent.InspectorServiceUnsubscribeFromEvent,
    });
}
catch (ApiException<UnsubscribeFromEventError> ex)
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

<code>[UnsubscribeFromEventOperationRequest](src/AmazonInspector/Requests/Operations/UnsubscribeFromEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UnsubscribeFromEventError](src/AmazonInspector/Errors/UnsubscribeFromEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateConnectorScanConfiguration(UpdateConnectorScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates scan configuration settings for resources associated with an Amazon Web Services Config connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateConnectorScanConfiguration(new UpdateConnectorScanConfigurationRequest
    {
        Body = new ConnectorscanconfigurationUpdateRequest
        {
            AwsConfigConnectorArn = "arn:aws:config:us-east-1:123456789012:connector/azure/a7bc5463-04ce-4b52-901e-f26f7292a4a7/2fbed4bd-5b95-4947-a751-8defc76ecdae",
            ScanConfiguration = new ConnectorScanConfiguration
            {
                ContainerImageScanning = new ConnectorContainerImageScanConfiguration
                {
                    PushDuration = "DAYS_30",
                    PullDuration = "DAYS_14",
                },
            },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateConnectorScanConfigurationError> ex)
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

<code>[UpdateConnectorScanConfigurationRequest](src/AmazonInspector/Requests/Operations/UpdateConnectorScanConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorScanConfigurationError](src/AmazonInspector/Errors/UpdateConnectorScanConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OrganizationConfiguration

> Source: [OrganizationConfiguration](src/AmazonInspector/Api/OrganizationConfiguration.cs)

<details>
<summary><code>Task&lt;DescribeOrganizationConfigurationResponse&gt; DescribeOrganizationConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe Amazon Inspector configuration settings for an Amazon Web Services organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationConfiguration.DescribeOrganizationConfiguration();
    // TODO: Handle 'response' of type DescribeOrganizationConfigurationResponse
}
catch (ApiException<DescribeOrganizationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOrganizationConfigurationResponse](src/AmazonInspector/Models/DescribeOrganizationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[DescribeOrganizationConfigurationError](src/AmazonInspector/Errors/DescribeOrganizationConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateOrganizationConfigurationResponse&gt; UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configurations for your Amazon Inspector organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationConfiguration.UpdateOrganizationConfiguration(
        new UpdateOrganizationConfigurationRequest());
    // TODO: Handle 'response' of type UpdateOrganizationConfigurationResponse
}
catch (ApiException<UpdateOrganizationConfigurationError> ex)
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

<code>[UpdateOrganizationConfigurationRequest](src/AmazonInspector/Requests/OrganizationConfiguration/UpdateOrganizationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateOrganizationConfigurationResponse](src/AmazonInspector/Models/UpdateOrganizationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UpdateOrganizationConfigurationError](src/AmazonInspector/Errors/UpdateOrganizationConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Reporting

> Source: [Reporting](src/AmazonInspector/Api/Reporting.cs)

<details>
<summary><code>Task&lt;CancelFindingsReportResponse&gt; CancelFindingsReport(CancelFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the given findings report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reporting.CancelFindingsReport(new CancelFindingsReportRequest());
    // TODO: Handle 'response' of type CancelFindingsReportResponse
}
catch (ApiException<CancelFindingsReportError> ex)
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

<code>[CancelFindingsReportRequest](src/AmazonInspector/Requests/Reporting/CancelFindingsReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelFindingsReportResponse](src/AmazonInspector/Models/CancelFindingsReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CancelFindingsReportError](src/AmazonInspector/Errors/CancelFindingsReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFindingsReportResponse&gt; CreateFindingsReport(CreateFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a finding report. By default only ACTIVE findings are returned in the report. To see SUPRESSED or CLOSED findings you must specify a value for the findingStatus filter criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reporting.CreateFindingsReport(new CreateFindingsReportRequest());
    // TODO: Handle 'response' of type CreateFindingsReportResponse
}
catch (ApiException<CreateFindingsReportError> ex)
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

<code>[CreateFindingsReportRequest](src/AmazonInspector/Requests/Reporting/CreateFindingsReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFindingsReportResponse](src/AmazonInspector/Models/CreateFindingsReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateFindingsReportError](src/AmazonInspector/Errors/CreateFindingsReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFindingsReportStatusResponse&gt; GetFindingsReportStatus2(GetFindingsReportStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of a findings report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reporting.GetFindingsReportStatus2(new GetFindingsReportStatus2Request());
    // TODO: Handle 'response' of type GetFindingsReportStatusResponse
}
catch (ApiException<GetFindingsReportStatus2Error> ex)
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

<code>[GetFindingsReportStatus2Request](src/AmazonInspector/Requests/Reporting/GetFindingsReportStatus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFindingsReportStatusResponse](src/AmazonInspector/Models/GetFindingsReportStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetFindingsReportStatus2Error](src/AmazonInspector/Errors/GetFindingsReportStatus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sbomexport

> Source: [Sbomexport](src/AmazonInspector/Api/Sbomexport.cs)

<details>
<summary><code>Task&lt;CancelSbomExportResponse&gt; CancelSbomExport(CancelSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a software bill of materials (SBOM) report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sbomexport.CancelSbomExport(new CancelSbomExportRequest());
    // TODO: Handle 'response' of type CancelSbomExportResponse
}
catch (ApiException<CancelSbomExportError> ex)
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

<code>[CancelSbomExportRequest](src/AmazonInspector/Requests/Sbomexport/CancelSbomExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelSbomExportResponse](src/AmazonInspector/Models/CancelSbomExportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CancelSbomExportError](src/AmazonInspector/Errors/CancelSbomExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSbomExportResponse&gt; CreateSbomExport(CreateSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a software bill of materials (SBOM) report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sbomexport.CreateSbomExport(new CreateSbomExportRequest());
    // TODO: Handle 'response' of type CreateSbomExportResponse
}
catch (ApiException<CreateSbomExportError> ex)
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

<code>[CreateSbomExportRequest](src/AmazonInspector/Requests/Sbomexport/CreateSbomExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSbomExportResponse](src/AmazonInspector/Models/CreateSbomExportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[CreateSbomExportError](src/AmazonInspector/Errors/CreateSbomExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSbomExportResponse&gt; GetSbomExport(GetSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details of a software bill of materials (SBOM) report.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sbomexport.GetSbomExport(new GetSbomExportRequest());
    // TODO: Handle 'response' of type GetSbomExportResponse
}
catch (ApiException<GetSbomExportError> ex)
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

<code>[GetSbomExportRequest](src/AmazonInspector/Requests/Sbomexport/GetSbomExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSbomExportResponse](src/AmazonInspector/Models/GetSbomExportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[GetSbomExportError](src/AmazonInspector/Errors/GetSbomExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scanning

> Source: [Scanning](src/AmazonInspector/Api/Scanning.cs)

<details>
<summary><code>Task&lt;DisableResponse&gt; Disable2(Disable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables Amazon Inspector scans for one or more Amazon Web Services accounts. Disabling all scan types in an account disables the Amazon Inspector service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scanning.Disable2(new Disable2Request());
    // TODO: Handle 'response' of type DisableResponse
}
catch (ApiException<Disable2Error> ex)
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

<code>[Disable2Request](src/AmazonInspector/Requests/Scanning/Disable2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisableResponse](src/AmazonInspector/Models/DisableResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[Disable2Error](src/AmazonInspector/Errors/Disable2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EnableResponse&gt; Enable2(Enable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables Amazon Inspector scans for one or more Amazon Web Services accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scanning.Enable2(new Enable2Request());
    // TODO: Handle 'response' of type EnableResponse
}
catch (ApiException<Enable2Error> ex)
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

<code>[Enable2Request](src/AmazonInspector/Requests/Scanning/Enable2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnableResponse](src/AmazonInspector/Models/EnableResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[Enable2Error](src/AmazonInspector/Errors/Enable2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StatusApi

> Source: [StatusApi](src/AmazonInspector/Api/StatusApi.cs)

<details>
<summary><code>Task&lt;BatchGetAccountStatusResponse&gt; BatchGetAccountStatus(BatchGetAccountStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the Amazon Inspector status of multiple Amazon Web Services accounts within your environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StatusApi.BatchGetAccountStatus(new BatchGetAccountStatusRequest());
    // TODO: Handle 'response' of type BatchGetAccountStatusResponse
}
catch (ApiException<BatchGetAccountStatusError> ex)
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

<code>[BatchGetAccountStatusRequest](src/AmazonInspector/Requests/StatusApi/BatchGetAccountStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetAccountStatusResponse](src/AmazonInspector/Models/BatchGetAccountStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[BatchGetAccountStatusError](src/AmazonInspector/Errors/BatchGetAccountStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonInspector/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags attached to a given resource.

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

<code>[ListTagsForResourceOperationRequest](src/AmazonInspector/Requests/Tags/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonInspector/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonInspector/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResourceInspector2TagsApi(ListTagsForResourceInspector2TagsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags associated with an assessment template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResourceInspector2TagsApi(new ListTagsForResourceInspector2TagsApiRequest
    {
        XAmzTarget = XAmzTargetInspector2TagsApi.InspectorServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceInspector2TagsApiError> ex)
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

<code>[ListTagsForResourceInspector2TagsApiRequest](src/AmazonInspector/Requests/Tags/ListTagsForResourceInspector2TagsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceInspector2TagsApiError](src/AmazonInspector/Errors/ListTagsForResourceInspector2TagsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetTagsForResource(SetTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets tags (key and value pairs) to the assessment template that is specified by the ARN of the assessment template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.SetTagsForResource(new SetTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetSetTagsForResource.InspectorServiceSetTagsForResource,
    });
}
catch (ApiException<SetTagsForResourceError> ex)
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

<code>[SetTagsForResourceOperationRequest](src/AmazonInspector/Requests/Tags/SetTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[SetTagsForResourceError](src/AmazonInspector/Errors/SetTagsForResourceError.cs)&gt;</code>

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

Adds tags to a resource.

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
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonInspector/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonInspector/Errors/TagResourceError.cs)&gt;</code>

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

Removes tags from a resource.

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

<code>[UntagResourceRequest](src/AmazonInspector/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonInspector/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UsageApi

> Source: [UsageApi](src/AmazonInspector/Api/UsageApi.cs)

<details>
<summary><code>Task&lt;ListUsageTotalsResponse&gt; ListUsageTotals(ListUsageTotalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Amazon Inspector usage totals over the last 30 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UsageApi.ListUsageTotals(new ListUsageTotalsRequest());
    // TODO: Handle 'response' of type ListUsageTotalsResponse
}
catch (ApiException<ListUsageTotalsError> ex)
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

<code>[ListUsageTotalsRequest](src/AmazonInspector/Requests/UsageApi/ListUsageTotalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListUsageTotalsResponse](src/AmazonInspector/Models/ListUsageTotalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[ListUsageTotalsError](src/AmazonInspector/Errors/ListUsageTotalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Vulnerabilities

> Source: [Vulnerabilities](src/AmazonInspector/Api/Vulnerabilities.cs)

<details>
<summary><code>Task&lt;SearchVulnerabilitiesResponse&gt; SearchVulnerabilities(SearchVulnerabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon Inspector coverage details for a specific vulnerability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vulnerabilities.SearchVulnerabilities(new SearchVulnerabilitiesRequest());
    // TODO: Handle 'response' of type SearchVulnerabilitiesResponse
}
catch (ApiException<SearchVulnerabilitiesError> ex)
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

<code>[SearchVulnerabilitiesRequest](src/AmazonInspector/Requests/Vulnerabilities/SearchVulnerabilitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchVulnerabilitiesResponse](src/AmazonInspector/Models/SearchVulnerabilitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonInspector/Core/Exceptions/ApiException.cs)&lt;[SearchVulnerabilitiesError](src/AmazonInspector/Errors/SearchVulnerabilitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

