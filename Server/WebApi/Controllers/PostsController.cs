using Microsoft.AspNetCore.Mvc;
using ApiContracts.DTOs;
using RepositoryContracts;
using Entities;
using System;
using System.Linq;

namespace ForumWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;

        public PostsController(IPostRepository postRepository, IUserRepository userRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
        }

        [HttpPost]
        public IActionResult CreatePost([FromBody] CreatePostDto createPostDto)
        {
            try
            {
                // Verify author exists
                var author = _userRepository.GetById(createPostDto.UserId);
                if (author == null)
                {
                    return BadRequest("Author not found");
                }

                // Create new post
                var post = new Post
                {
                    Title = createPostDto.Title,
                    Body = createPostDto.Body,
                    UserId = createPostDto.UserId
                };

                _postRepository.Add(post);

                // Return the created post as DTO
                var postDto = new PostDto
                {
                    Id = post.Id,
                    Title = post.Title,
                    Body = post.Body,
                    UserId = post.UserId
                };

                return CreatedAtAction(nameof(GetPost), new { id = post.Id }, postDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetAllPosts([FromQuery] string? titleContains = null, [FromQuery] int? authorId = null)
        {
            try
            {
                var posts = _postRepository.GetAll();
                
                // Apply filters based on query parameters
                if (!string.IsNullOrEmpty(titleContains))
                {
                    posts = posts.Where(p => p.Title.Contains(titleContains, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (authorId.HasValue)
                {
                    posts = posts.Where(p => p.UserId == authorId.Value).ToList();
                }

                var postDtos = posts.Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Body = p.Body,
                    UserId = p.UserId
                }).ToList();

                return Ok(postDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetPost(int id)
        {
            try
            {
                var post = _postRepository.GetById(id);
                if (post == null)
                {
                    return NotFound();
                }

                var postDto = new PostDto
                {
                    Id = post.Id,
                    Title = post.Title,
                    Body = post.Body,
                    UserId = post.UserId
                };

                return Ok(postDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePost(int id, [FromBody] PostDto updatePostDto)
        {
            try
            {
                var existingPost = _postRepository.GetById(id);
                if (existingPost == null)
                {
                    return NotFound();
                }

                // Update post properties
                existingPost.Title = updatePostDto.Title;
                existingPost.Body = updatePostDto.Body;

                _postRepository.Update(existingPost);

                return Ok(updatePostDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePost(int id)
        {
            try
            {
                var post = _postRepository.GetById(id);
                if (post == null)
                {
                    return NotFound();
                }

                _postRepository.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}