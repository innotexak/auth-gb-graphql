class Profile {
    constructor() {
        this.bindUpdateUser();
        this.bindDeleteUser();
        this.bindAvatarUpload();
        this.bindEditToggle();
    }


    bindEditToggle() {
        const editBtn = document.getElementById('editProfileBtn');
        const cancelBtn = document.getElementById('cancelBtn');
        const displayView = document.getElementById('displayView');
        const editView = document.getElementById('editView');

        if (!editBtn || !displayView || !editView) return;

        // Show edit form
        editBtn.addEventListener('click', () => {
            displayView.style.display = 'none';
            editView.style.display = 'block';
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });

        // Cancel edit
        cancelBtn?.addEventListener('click', () => {
            editView.style.display = 'none';
            displayView.style.display = 'block';
        });
    }

    bindDeleteUser() {
        const deleteBtn = document.getElementById('deleteAccountBtn');
        if (!deleteBtn) return;

        deleteBtn.addEventListener('click', () => {
            if (!confirm('Are you sure you want to delete your account?')) return;

            fetch('?handler=DeleteUser', {
                method: 'POST',
                headers: {
                    'RequestVerificationToken':
                        document.querySelector('input[name="__RequestVerificationToken"]').value
                }
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        alert('Account deleted');
                        window.location.href = '/Auth/Login';
                    } else {
                        alert(data.message || 'Failed to delete account');
                    }
                })
                .catch(() => alert('Something went wrong'));
        });
    }


    bindAvatarUpload() {
        const changeBtn = document.getElementById('changeAvatarBtn');
        const input = document.getElementById('avatarInput');

        changeBtn?.addEventListener('click', () => input.click());

        input?.addEventListener('change', async (e) => {
            const file = e.target.files[0];
            if (!file) return;

            const formData = new FormData();
            formData.append('file', file);

            // Show a "Loading" state on the avatar
            changeBtn.disabled = true;
            changeBtn.innerHTML = '...';

            try {
                const response = await fetch('?handler=UploadAvatar', {
                    method: 'POST',
                    headers: {
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value,
                        'GraphQL-Preflight': '1'
                    },
                    body: formData
                });

                const result = await response.json();

                // GraphQL returns nested data: data.upload.statusCode
                const status = result?.data?.upload?.statusCode;

                if (response.ok && status === 200) {
                    alert('Avatar updated successfully!');
                    window.location.reload();
                } else {
                    console.log("upload errorr", err)
                    alert(result?.errors ? result.errors[0].message : "Upload failed.");
                }
            } catch (err) {
                console.log(err);
                alert("An error occurred during upload.");
            } finally {
                changeBtn.disabled = false;
                changeBtn.innerHTML = '<svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path d="M12 4v16m8-8H4"></path></svg>';
            }
        });
    }


    bindUpdateUser() {
        const saveBtn = document.getElementById('saveBtn');
        if (!saveBtn) return;

        saveBtn.addEventListener('click', async () => {
            const uiMessage = document.getElementById('uiMessage');
            const uiText = document.getElementById('uiMessageText');

            // Create the DTO object
            const formData = {
                firstName: document.getElementById('firstName').value,
                lastName: document.getElementById('lastName').value,
                bio: document.getElementById('bio').value,
                preferences: {
                    emailNotification: document.getElementById('emailNotification').checked,
                    profileVisibility: document.getElementById('profileVisibility').value // e.g., "PUBLIC"
                }
            };

            // Wrap it so the key is "input"
            const payload = { input: formData };

            saveBtn.disabled = true;
            saveBtn.textContent = 'Saving...';

            try {
                const response = await fetch('?handler=UpdateProfile', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                    },
                    body: JSON.stringify(payload)
                });

                const result = await response.json();
                const gqlData = result?.data?.updateUserDetails;

                uiMessage.classList.remove('hidden');

                if (response.ok && (gqlData?.statusCode === 200 || gqlData?.statusCode === 201)) {
                    uiMessage.className = "p-4 mb-4 text-sm text-green-700 bg-green-50 border border-green-200 rounded-lg";
                    uiText.textContent = gqlData.message || "Profile updated successfully!";
                    setTimeout(() => window.location.reload(), 1500);
                } else {
                    uiMessage.className = "p-4 mb-4 text-sm text-red-700 bg-red-50 border border-red-200 rounded-lg";
                    uiText.textContent = result.errors ? result.errors[0].message : (gqlData?.message || "Update failed.");
                    saveBtn.disabled = false;
                    saveBtn.textContent = 'Save Changes';
                }
            } catch (err) {
                console.error(err);
                saveBtn.disabled = false;
            }
        });
    }
}

document.addEventListener('DOMContentLoaded', () => {
    new Profile();
});
