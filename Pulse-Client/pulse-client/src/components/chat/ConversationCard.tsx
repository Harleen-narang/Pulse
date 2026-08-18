import { Conversation } from "../../types/Conversation";

interface Props {
    conversation: Conversation;
    onClick: () => void;
}

export default function ConversationCard({
    conversation,
    onClick
}: Props) {

    return (

        <button
            onClick={onClick}
            className={`w-full flex items-center justify-between p-4 border-b hover:bg-gray-100 transition ${
                conversation.hasUnread ? "bg-blue-50" : ""
            }`}
        >

            <div className="flex items-center gap-3">

                <img
                    src={
                        conversation.profileImageUrl ||
                        `https://ui-avatars.com/api/?name=${conversation.username}`
                    }
                    className="w-12 h-12 rounded-full object-cover"
                />

                <div className="text-left">

                    <div
                        className={`${
                            conversation.hasUnread
                                ? "font-bold text-black"
                                : "font-semibold"
                        }`}
                    >
                        @{conversation.username}
                    </div>

                    <div
                        className={`truncate w-44 ${
                            conversation.hasUnread
                                ? "font-semibold text-black"
                                : "text-sm text-gray-500"
                        }`}
                    >
                        {conversation.lastMessage || "No messages"}
                    </div>

                </div>

            </div>

            <div className="flex flex-col items-end gap-2">

                {conversation.lastMessageAt && (

                    <span className="text-xs text-gray-400">
                        {new Date(conversation.lastMessageAt).toLocaleTimeString([], {
                            hour: "2-digit",
                            minute: "2-digit"
                        })}
                    </span>

                )}

                {conversation.unreadCount > 0 && (

                    <div className="min-w-[22px] h-[22px] px-2 rounded-full bg-blue-600 text-white text-xs flex items-center justify-center font-semibold">
                        {conversation.unreadCount}
                    </div>

                )}

            </div>

        </button>

    );
}