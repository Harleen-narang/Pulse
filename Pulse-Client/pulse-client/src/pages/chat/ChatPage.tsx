import { useEffect, useState } from "react";
import MainLayout from "../../layouts/MainLayout";
import ConversationList from "../../components/chat/ConversationList";
import ChatWindow from "../../components/chat/ChatWindow";
import { Conversation } from "../../types/Conversation";
import { getCurrentUserId } from "../../utils/auth";

export default function ChatPage() {

    const [selectedChat, setSelectedChat] =
        useState<Conversation | null>(null);
        const [refreshKey, setRefreshKey] = useState(0);
const currentUserId = getCurrentUserId();

    return (

        <MainLayout>

            <div className="h-[calc(100vh-100px)] bg-white rounded-xl shadow flex overflow-hidden">


                <div className="w-1/3 border-r">

                    <ConversationList
                    key={refreshKey}
                        onSelect={setSelectedChat}
                    />

                </div>



                <div className="flex-1">

                    {
                        selectedChat ?

                        <ChatWindow
                            conversation={selectedChat}
                            onSeen={() => setRefreshKey(prev => prev + 1)}
                        />

                        :

                        <div className="h-full flex items-center justify-center text-gray-500">

                            Select a chat

                        </div>
                    }

                </div>


            </div>


        </MainLayout>

    );
}