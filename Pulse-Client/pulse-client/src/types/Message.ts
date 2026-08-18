export interface Message {

    id: string;

    senderId: string;

    senderUsername: string;

    content: string;

    createdAt: string;

    isRead: boolean;
     seenAt?:string;
}