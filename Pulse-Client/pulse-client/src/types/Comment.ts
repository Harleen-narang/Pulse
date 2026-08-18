export interface Comment {
    id: string;
    userId: string;
    username: string;
    profileImageUrl?: string;
    content: string;
    createdAt: string;
    commentsCount: number;
    replies: Comment[];
}