import { useEffect, useState } from "react";
import { getConversations } from "../../api/chatApi";
import { Conversation } from "../../types/Conversation";
import ConversationCard from "./ConversationCard";


interface Props {

    onSelect:(conversation:Conversation)=>void;

}


export default function ConversationList({
    onSelect
}:Props){


    const [conversations,setConversations]
    = useState<Conversation[]>([]);



    useEffect(()=>{

        load();

    },[]);



    async function load(){

        const data = await getConversations();

        setConversations(data);

    }



    return (

        <div>

            <h2 className="text-2xl font-bold p-5">
                Chats
            </h2>


            <div>

            {
                conversations.map(item=>(

                    <ConversationCard

                        key={item.conversationId}

                        conversation={item}

                        onClick={()=>onSelect(item)}

                    />

                ))
            }

            </div>


        </div>

    );

}