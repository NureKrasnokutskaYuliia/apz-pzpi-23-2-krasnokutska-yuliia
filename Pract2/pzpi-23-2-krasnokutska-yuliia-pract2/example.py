def create_post(user_id, media_url):
    post = Post.objects.create(user_id=user_id, image_url=media_url)    task_queue.push({
        'action': 'PROCESS_IMAGE',
        'post_id': post.id,
        'filters': 'lo-fi'
   })
    Cache.invalidate_feed(user_id)
    return post_status_201

@app.task
def process_image_upload(post_id, image_path):
    post = Post.objects.get(id=post_id)
    generate_thumbnails(image_path)
    is_safe = ai_safety_check(image_path)

    if is_safe:
        post.status = 'PUBLISHED'
    else:
        post.status = 'REJECTED'
    post.save()

def upload_view(request):
    post = create_pending_post(request.user, request.files['image'])
    process_image_upload.delay(post.id, post.image.path)
    return JsonResponse({"status": "processing", "post_id": post.id}, status=202)

def get_like_count(post_id):
    cache_key = f"post_likes:{post_id}"
    count = redis.get(cache_key)

    if count is None:
        count = Post.objects.get(id=post_id).likes.count()
        redis.setex(cache_key, 300, count)

    return int(count)

query GetUserProfile($username: String!) {
  user(username: $username) {
    id
    full_name
    biography
    posts(first: 12) {
      edges {
        node {
          display_url
          like_count
        }
      }
    }
    following_count
  }
}