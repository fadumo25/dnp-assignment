using Microsoft.AspNetCore.Mvc;
using ApiContracts.DTOs;
using RepositoryContracts;
using Entities;

namespace ForumWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPostRepository _postRepository;

        public CommentsController(ICommentRepository commentRepository, IUserRepository userRepository, IPostRepository postRepository)
        {
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _postRepository = postRepository;
        }

        [HttpPost]
        public IActionResult CreateComment([FromBody] CreateCommentDto createCommentDto)
        {
            try
            {
                // Verify user exists
                var user = _userRepository.GetById(createCommentDto.UserId);
                if (user == null)
                {
                    return BadRequest("User not found");
                }

                // Verify post exists
                var post = _postRepository.GetById(createCommentDto.PostId);
                if (post == null)
                {
                    return BadRequest("Post not found");
                }

                // Create new comment
                var comment = new Comment
                {
                    Body = createCommentDto.Body,
                    UserId = createCommentDto.UserId,
                    PostId = createCommentDto.PostId
                };

                _commentRepository.Add(comment);

                // Return the created comment as DTO
                var commentDto = new CommentDto
                {
                    Id = comment.Id,
                    Body = comment.Body,
                    UserId = comment.UserId,
                    PostId = comment.PostId
                };

                return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, commentDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetComments([FromQuery] int? userId = null, [FromQuery] int? postId = null)
        {
            try
            {
                List<Comment> comments;

                // Apply filters based on query parameters
                if (userId.HasValue && postId.HasValue)
                {
                    comments = _commentRepository.GetAll()
                        .Where(c => c.UserId == userId && c.PostId == postId)
                        .ToList();
                }
                else if (userId.HasValue)
                {
                    comments = _commentRepository.GetAll()
                        .Where(c => c.UserId == userId)
                        .ToList();
                }
                else if (postId.HasValue)
                {
                    comments = _commentRepository.GetAll()
                        .Where(c => c.PostId == postId)
                        .ToList();
                }
                else
                {
                    comments = _commentRepository.GetAll();
                }

                var commentDtos = comments.Select(c => new CommentDto
                {
                    Id = c.Id,
                    Body = c.Body,
                    UserId = c.UserId,
                    PostId = c.PostId
                }).ToList();

                return Ok(commentDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetComment(int id)
        {
            try
            {
                var comment = _commentRepository.GetById(id);
                if (comment == null)
                {
                    return NotFound();
                }

                var commentDto = new CommentDto
                {
                    Id = comment.Id,
                    Body = comment.Body,
                    UserId = comment.UserId,
                    PostId = comment.PostId
                };

                return Ok(commentDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateComment(int id, [FromBody] CommentDto updateCommentDto)
        {
            try
            {
                var existingComment = _commentRepository.GetById(id);
                if (existingComment == null)
                {
                    return NotFound();
                }

                // Update comment properties
                existingComment.Body = updateCommentDto.Body;

                _commentRepository.Update(existingComment);

                return Ok(updateCommentDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteComment(int id)
        {
            try
            {
                var comment = _commentRepository.GetById(id);
                if (comment == null)
                {
                    return NotFound();
                }

                _commentRepository.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}