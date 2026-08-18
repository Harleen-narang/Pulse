import { useEffect, useState } from "react";
import { Post } from "../../types/post";
import { getLikes, likePost, unlikePost } from "../../api/postApi";
import CommentModal from "../comments/CommentModal";

interface Props {
    post: Post;
}

export default function PostCard({ post }: Props) {

    // const [likes, setLikes] = useState(0);
    // const [liked, setLiked] = useState(false);
    const [likes, setLikes] = useState(post.likesCount);
const [liked, setLiked] = useState(post.isLiked);
const [commentOpen, setCommentOpen] = useState(false);
const [commentCount, setCommentCount] = useState(post.commentsCount);
    // useEffect(() => {

    //     loadLikes();

    // }, []);

    async function loadLikes() {

        try {

            const data = await getLikes(post.id);

            setLikes(data.likesCount);

            setLiked(data.isLiked);

        }
        catch {

        }

    }

    async function toggleLike() {

        try {

           if (liked) {
    await unlikePost(post.id);
    setLiked(false);
    setLikes(prev => prev - 1);
} else {
    await likePost(post.id);
    setLiked(true);
    setLikes(prev => prev + 1);
}

        }
        catch (err) {

            console.log(err);

        }

    }

   return (

    <div className="bg-white rounded-xl shadow mb-6 overflow-hidden">

        <div className="p-4">

            <div className="flex justify-between">

                <div>

                    <h2 className="font-bold">
                        @{post.username}
                    </h2>

                    <p className="text-gray-500 text-sm">
                        {post.location}
                    </p>

                </div>

                <span className="text-sm text-gray-400">
                    {new Date(post.createdAt).toLocaleString()}
                </span>

            </div>

        </div>

        <img
            src={post.imageUrl}
            className="w-full max-h-[500px] object-cover"
        />

        <div className="p-4">

            <p className="mb-4">
                {post.caption}
            </p>

            <div className="flex gap-5">

                <button
    onClick={toggleLike}
    className={`font-semibold ${liked ? "text-red-600" : ""}`}
>
    ❤️ {likes}
</button>

<button onClick={() => setCommentOpen(true)}>
    💬 {commentCount}
</button>

            </div>

        </div>

       <CommentModal
    postId={post.id}
    open={commentOpen}
    onClose={() => setCommentOpen(false)}
    onCommentAdded={() => setCommentCount(prev => prev + 1)}
/>

    </div>

);

}