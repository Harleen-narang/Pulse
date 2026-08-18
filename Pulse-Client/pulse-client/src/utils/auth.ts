import { jwtDecode } from "jwt-decode";

export function getCurrentUserId() {

    const token = localStorage.getItem("token");

    if (!token)
        return "";

    const decoded: any = jwtDecode(token);

    return (
        decoded[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
        ] || decoded.sub
    );
}