using Asp.Versioning;
using DonationHub.Api.Contracts.Campaign;
using DonationHub.Application.Common.Model;
using DonationHub.Application.Features.Campaigns.Commands.Cancel;
using DonationHub.Application.Features.Campaigns.Commands.Create;
using DonationHub.Application.Features.Campaigns.Commands.Delete;
using DonationHub.Application.Features.Campaigns.Commands.Update;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Application.Features.Campaigns.Queries.GetById;
using DonationHub.Application.Features.Campaigns.Queries.GetList;
using DonationHub.Application.Features.Campaigns.Queries.GetMine;
using DonationHub.Application.Features.Campaigns.Queries.GetSuccessStories;
using DonationHub.Application.Features.SecurityManager.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace DonationHub.Api.Controllers
{
    [Route("api/v{version:apiVersion}/campaigns")]    
    [ApiVersion("1.0")]
    [Tags("Campaigns")]
    public class CampaignsController(ISender sender) : ApiController
    {
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PagedList<PublicCampaignListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [EndpointName("GetCampaignsV1")]
        [EndpointSummary("Gets a paginated list of campaigns")]
        [EndpointDescription("Returns a paginated list of active campaigns. Supports searching by title, filtering by category and status, and sorting by creation date, end date, or raised amount.")]

        public async Task<IActionResult> GetAll([FromQuery] GetCampaignsRequest request, [FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
        {
            var query = new GetCampaignsQuery(
                SearchTerm: request.SearchTerm,
                Status: request.Status,
                CategoryId: request.CategoryId,
                SortColumn: request.SortColumn,
                IsDescending: request.IsDescending,
                PageNumber: request.PageNumber,
                PageSize: request.PageSize);

            var result = await sender.Send(query, cancellationToken);

            return result.IsError
                    ? Problem(result.Errors.ToList())
                    : Ok(result.Value);
        }

        [HttpGet("success-stories")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PagedList<PublicCampaignListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [EndpointName("GetSuccessStoriesV1")]
        [EndpointSummary("Gets a paginated list of successful campaigns")]
        [EndpointDescription("Returns a paginated list of completed campaigns. Supports searching by title and sorting by creation date, end date, or raised amount.")]
        public async Task<IActionResult> GetSuccessStories([FromQuery] GetSuccessStoriesRequest request, [FromHeader(Name = "Accept-Language")] string? acceptLanguage,CancellationToken cancellationToken) 
        {
            var query = new GetSuccessStoriesQuery(request.SearchTerm, request.SortColumn, request.IsDescending, request.PageNumber, request.PageSize);

            var result = await sender.Send(query, cancellationToken);

            return result.IsError
                ? Problem(result.Errors.ToList())
                : Ok(result.Value);
        }



        [HttpGet("{id:guid}", Name = "GetCampaignById")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PublicCampaignDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [EndpointName("GetCampaignByIdV1")]
        [EndpointSummary("Gets a campaign by ID")]
        [EndpointDescription("Returns detailed information about the specified campaign if found.")]
        public async Task<IActionResult> GetById(Guid id, [FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
        {

            var result = await sender.Send(new GetCampaignByIdQuery(id),cancellationToken);

            return result.IsError
                   ? Problem(result.Errors.ToList())
                   : Ok(result.Value);
                        
            
        }

        [HttpPost]
        [Authorize(Policy = Policies.CampaignManagement)]
        [EndpointName("CreateCampaignV1")]
        [EndpointSummary("Creates a new campaign.")]
        [EndpointDescription("Creates a new campaign with bilingual content. The campaign is created with Active status and zero raised amount. Only administrators can create campaigns.")]
        [ProducesResponseType(typeof(AdminCampaignDetailsDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody]CreateCampaignRequest request,CancellationToken cancellationToken) 
        {
            var command = new CreateCampaignCommand(
                TitleAr: request.TitleAr,
                TitleEn: request.TitleEn,
                DescriptionAr: request.DescriptionAr,
                DescriptionEn: request.DescriptionEn,
                GoalAmount: request.GoalAmount,
                EndDate: request.EndDate,
                CategoryId: request.CategoryId,
                BannerFileName: request.BannerFileName);

            var result = await sender.Send(command, cancellationToken);

            return result.IsError
                   ? Problem(result.Errors.ToList())
                   :  CreatedAtRoute(
                                     "GetCampaignById",
                                     new
                                     {
                                         version = "1.0",
                                         id = result.Value.Id
                                     },
                                     result.Value);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy =Policies.CampaignManagement)]
        [ProducesResponseType(typeof(AdminCampaignDetailsDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [EndpointName("UpdateCampaignV1")]
        [EndpointSummary("Updates an existing campaign")]

        public async Task<IActionResult> Update(Guid id,UpdateCampaignRequest request, CancellationToken cancellationToken) 
        {
            var command = new UpdateCampaignCommand(
                Id: id,
                TitleAr: request.TitleAr,
                TitleEn: request.TitleEn,
                DescriptionAr: request.DescriptionAr,
                DescriptionEn: request.DescriptionEn,
                GoalAmount: request.GoalAmount,
                EndDate: request.EndDate,
                CategoryId: request.CategoryId,
                RowVersion: request.RowVersion);

            var result = await sender.Send(command,cancellationToken);

            return result.IsError
                   ? Problem(result.Errors.ToList())
                   : Ok(result.Value);
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Policy =Policies.CampaignManagement)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [EndpointName("DeleteCampaignV1")]
        [EndpointSummary("Deletes an existing campaign")]

        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteCampaignCommand(id), ct);
            return result.IsError
                   ? Problem(result.Errors.ToList())
                   : NoContent();
        }


        [HttpPost("{id:guid}/cancel")]
        [Authorize(Policy =Policies.CampaignManagement)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [EndpointName("CancelCampaignV1")]
        [EndpointSummary("Cancels an existing campaign.")]
        public async Task<IActionResult> Cancel(
            Guid id,
            CancelCampaignRequest request,
            CancellationToken cancellationToken)
        {

            var result = await sender.Send(new CancelCampaignCommand(id, request.RowVersion), cancellationToken);

            return result.IsError
                   ? Problem(result.Errors.ToList())
                   : NoContent();
        }


        [HttpGet("mine")]
        [Authorize(Roles = RoleNames.CampaignManager)]
        [ProducesResponseType(typeof(PagedList<MyCampaignListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [EndpointName("GetMyCampaigns")]
        [EndpointSummary("Get the current campaign manager's campaigns")]
        [EndpointDescription(
    "Returns a paginated list of campaigns created by the authenticated campaign manager, " +
    "including campaigns of all statuses. The response includes Arabic and English campaign " +
    "titles and category names. Results are ordered by creation date descending.")]
        public async Task<IActionResult> GetMine(
            [FromQuery] GetMyCampaignsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.IsError
                   ? Problem(result.Errors.ToList())
                   : Ok(result.Value);
        }


    }
}
