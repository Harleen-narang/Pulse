import { Message } from "../../types/Message";


interface Props{

message:Message;

}


export default function MessageBubble({
message
}:Props){


return (

<div className="bg-blue-500 text-white rounded-xl px-4 py-2 max-w-xs">

{message.content}


</div>

);

}