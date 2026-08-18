import { useEffect, useState } from "react";
import { Conversation } from "../../types/Conversation";
import { Message } from "../../types/Message";
import {
    getMessages,
    markConversationSeen as markConversationSeenApi
} from "../../api/chatApi";
import MessageInput from "./MessageInput";
import { getCurrentUserId } from "../../utils/auth";
import { connection } from "../../signalr/chatHub";

interface Props {
    conversation: Conversation;
     onSeen: () => void;
}

export default function ChatWindow({
    conversation,
    onSeen
}: Props) {

    const [messages, setMessages] = useState<Message[]>([]);

    const currentUserId = getCurrentUserId();

    useEffect(() => {

        initializeChat();

        return () => {

            connection.off("ReceiveMessage");
            connection.off("MessagesSeen");

            if (connection.state === "Connected") {

                connection.invoke(
                    "LeaveConversation",
                    conversation.conversationId
                );

            }

        };

    }, [conversation]);

    async function initializeChat() {

        try {

            // 1. Load existing messages
            const data = await getMessages(
                conversation.conversationId
            );

            setMessages(data);

            // 2. Mark incoming messages as seen
            await markConversationSeenApi(
                conversation.conversationId
            );
onSeen();
            // 3. Reload so UI gets updated isRead values
            const updated = await getMessages(
                conversation.conversationId
            );

            setMessages(updated);

            // 4. Connect SignalR
            await setupSignalR();

        }
        catch (err) {

            console.log(err);

        }

    }

    async function setupSignalR() {

        try {

            if (connection.state === "Disconnected") {

                await connection.start();

            }

            await connection.invoke(
                "JoinConversation",
                conversation.conversationId
            );

            connection.off("ReceiveMessage");

            connection.on(
                "ReceiveMessage",
                (message: Message) => {

                    setMessages(prev => [
                        ...prev,
                        message
                    ]);

                }
            );

            connection.off("MessagesSeen");

            connection.on(
                "MessagesSeen",
                async () => {

                    const updated = await getMessages(
                        conversation.conversationId
                    );

                    setMessages(updated);

                }
            );

        }
        catch (err) {

            console.log(err);

        }

    }

    return (

        <div className="h-full flex flex-col">

            {/* Header */}

            <div className="border-b p-4 font-bold text-xl">
                @{conversation.username}
            </div>

            {/* Messages */}

            <div className="flex-1 overflow-y-auto p-5">

                {messages.map(message => {

                    const mine =
                        message.senderId === currentUserId;

                    return (

                        <div
                            key={message.id}
                            className={`flex mb-4 ${
                                mine
                                    ? "justify-end"
                                    : "justify-start"
                            }`}
                        >

                            <div
                                className={`max-w-sm px-4 py-2 rounded-2xl ${
                                    mine
                                        ? "bg-blue-600 text-white"
                                        : "bg-gray-200 text-black"
                                }`}
                            >

                                {/* Message text */}

                                <div>
                                    {message.content}
                                </div>

                                {/* Time */}

                                <div
                                    className={`text-xs mt-1 ${
                                        mine
                                            ? "text-blue-100"
                                            : "text-gray-500"
                                    }`}
                                >

                                    {new Date(
                                        message.createdAt
                                    ).toLocaleTimeString([], {
                                        hour: "2-digit",
                                        minute: "2-digit"
                                    })}

                                    {/* Delivered / Seen */}

                                    {mine && (

                                        <div className="text-right mt-1">

                                            {message.isRead
                                                ? "Seen"
                                                : "Delivered"}

                                        </div>

                                    )}

                                </div>

                            </div>

                        </div>

                    );

                })}

            </div>

            {/* Input */}

            <MessageInput
                conversationId={conversation.conversationId}
                onSend={(message) => {

                    setMessages(prev => [
                        ...prev,
                        message
                    ]);

                }}
            />

        </div>

    );

}