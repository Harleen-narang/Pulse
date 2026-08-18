export interface Post {
    id: string;
    userId: string;
    username: string;
    caption: string;
    imageUrl: string;
    location: string;
    createdAt: string;
     likesCount: number;
    commentsCount: number;
    isLiked: boolean;
}