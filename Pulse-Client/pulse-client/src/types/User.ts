export interface User {
    id: string;
    firstName: string;
    lastName: string;
    username: string;
    profileImageUrl?: string;
    isVerified: boolean;
}