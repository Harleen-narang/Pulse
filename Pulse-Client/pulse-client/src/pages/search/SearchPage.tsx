import { useEffect, useState } from "react";
import MainLayout from "../../layouts/MainLayout";
import { searchUsers } from "../../api/userApi";
import { User } from "../../types/User";
import UserCard from "../../components/search/UserCard";

export default function SearchPage() {

    const [keyword, setKeyword] = useState("");
    const [users, setUsers] = useState<User[]>([]);

    useEffect(() => {

        if (keyword.length < 2) {

            setUsers([]);

            return;
        }

        const timer = setTimeout(loadUsers, 400);

        return () => clearTimeout(timer);

    }, [keyword]);

    async function loadUsers() {

        try {

            const data = await searchUsers(keyword);

            setUsers(data);

        }
        catch (err) {

            console.log(err);

        }

    }

    return (

        <MainLayout>

            <div className="max-w-2xl mx-auto">

                <h1 className="text-3xl font-bold mb-6">

                    Search

                </h1>

                <input
                    value={keyword}
                    onChange={(e) => setKeyword(e.target.value)}
                    placeholder="Search users..."
                    className="border rounded-xl w-full p-3 mb-6"
                />

                <div className="bg-white rounded-xl shadow">

                    {users.length === 0 && keyword.length >= 2 && (

                        <div className="p-6 text-center text-gray-500">

                            No users found

                        </div>

                    )}

                    {users.map(user => (

                        <UserCard
                            key={user.id}
                            user={user}
                        />

                    ))}

                </div>

            </div>

        </MainLayout>

    );

}