import { useState } from "react";
import { sendMessage } from "../../api/chatApi";


interface Props{

conversationId:string;

onSend:(message:any)=>void;

}


export default function MessageInput({
conversationId,
onSend
}:Props){


const [text,setText]=useState("");



async function send(){


if(!text.trim())
return;



const message =
await sendMessage(
conversationId,
text
);



onSend(message);


setText("");

}



return (

<div className="border-t p-4 flex gap-3">


<input

value={text}

onChange={(e)=>setText(e.target.value)}

className="flex-1 border rounded-lg px-4"

placeholder="Write message..."

/>


<button

onClick={send}

className="bg-blue-600 text-white px-5 rounded-lg"

>

Send

</button>


</div>

);


}