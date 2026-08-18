import { useEffect, useState } from "react";
import { Comment } from "../../types/Comment";
import { getComments, addComment } from "../../api/commentApi";
import CommentItem from "./CommentItem";
interface Props {
    postId: string;
    open: boolean;
    onClose: () => void;
    onCommentAdded: () => void;
}

export default function CommentModal({
    postId,
    open,
    onClose,
    onCommentAdded
}: Props) {

    const [comments, setComments] = useState<Comment[]>([]);
    const [content, setContent] = useState("");

    useEffect(() => {

        if (open)
            loadComments();

    }, [open]);

    async function loadComments() {

        try {

            const data = await getComments(postId);

            setComments(data);

        }
        catch (err) {

            console.log(err);

        }

    }

    async function sendComment() {

        if (!content.trim())
            return;

        try {

            const newComment = await addComment(postId, content);

            setComments([...comments, newComment]);
onCommentAdded();
            setContent("");

        }
        catch (err) {

            console.log(err);

        }

    }

    if (!open)
        return null;

    return (

        <div className="fixed inset-0 bg-black/50 flex justify-center items-center z-50">

            <div className="bg-white w-[500px] rounded-xl p-6">

                <div className="flex justify-between mb-4">

                    <h2 className="text-2xl font-bold">
                        Comments
                    </h2>

                    <button
                        onClick={onClose}
                        className="font-bold text-xl"
                    >
                        ✕
                    </button>

                </div>

                <div className="h-80 overflow-y-auto space-y-4">

                    {comments.map(comment => (

   <CommentItem
    key={comment.id}
    comment={comment}
    postId={postId}
    refresh={loadComments}
    onCommentAdded={onCommentAdded}
/>

))}

                </div>

                <div className="flex gap-2 mt-5">

                    <input
                        value={content}
                        onChange={(e) => setContent(e.target.value)}
                        placeholder="Write a comment..."
                        className="border flex-1 rounded-lg p-2"
                    />

                    <button
                        onClick={sendComment}
                        className="bg-blue-600 text-white px-5 rounded-lg"
                    >
                        Send
                    </button>

                </div>

            </div>

        </div>

    );

}