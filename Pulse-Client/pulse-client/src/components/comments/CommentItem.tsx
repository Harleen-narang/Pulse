import { useState, useRef, useEffect  } from "react";
import { Comment } from "../../types/Comment";
import { addComment } from "../../api/commentApi";


interface Props {
    comment: Comment;
    postId: string;
    refresh: () => void;
     onCommentAdded: () => void;
}

export default function CommentItem({
    comment,
    postId,
    refresh,
    onCommentAdded
}: Props) {

    const [replying, setReplying] = useState(false);
    const [reply, setReply] = useState("");
const inputRef = useRef<HTMLInputElement>(null);
useEffect(() => {
    if (replying) {
        inputRef.current?.focus();
    }
}, [replying]);
    async function sendReply() {

        if (!reply.trim())
            return;

        await addComment(
            postId,
            reply,
            comment.id,
            
        );
onCommentAdded();

        setReply("");

        setReplying(false);

        refresh();
    }

    return (

        <div className="mb-5">

            <div className="font-semibold">

                @{comment.username}

            </div>

            <div>

                {comment.content}

            </div>

            <div className="text-xs text-gray-500">

                {new Date(comment.createdAt).toLocaleString()}

            </div>

            <button
                className="text-blue-600 text-sm mt-1"
                onClick={() => setReplying(true)}
            >
                Reply
            </button>

            {replying && (

                <div className="ml-8 mt-2">

                   <input
    ref={inputRef}
    value={reply}
    onChange={(e) => setReply(e.target.value)}
    placeholder={`Reply to @${comment.username}`}
    className="border rounded p-2 w-full"
/>

                    <button
                        onClick={sendReply}
                        className="bg-blue-600 text-white rounded px-4 py-2 mt-2"
                    >
                        Send
                    </button>

                </div>

            )}

            <div className="ml-8 mt-4 border-l pl-4">

                {comment.replies?.map(reply => (

                  <CommentItem
    key={reply.id}
    comment={reply}
    postId={postId}
    refresh={refresh}
    onCommentAdded={onCommentAdded}
/>

                ))}

            </div>

        </div>

    );

}