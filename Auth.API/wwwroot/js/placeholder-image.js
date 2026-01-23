let currentImageUrl = '';
let currentImageTitle = '';

function openImageModal(id, imageUrl, imageTitle) {
    currentImageUrl = imageUrl;
    currentImageTitle = imageTitle;

    document.getElementById('modalImage').src = imageUrl;
    document.getElementById('modalTitle').textContent = imageTitle;
    document.getElementById('downloadLink').href = imageUrl;
    document.getElementById('imageModal').classList.remove('hidden');
    document.body.style.overflow = 'hidden';
}

function closeImageModal() {
    document.getElementById('imageModal').classList.add('hidden');
    document.body.style.overflow = 'auto';
}

function copyImageUrl() {
    navigator.clipboard.writeText(currentImageUrl).then(() => {
        const button = event.target;
        const originalText = button.textContent;
        button.textContent = 'Copied!';
        button.disabled = true;

        setTimeout(() => {
            button.textContent = originalText;
            button.disabled = false;
        }, 2000);
    }).catch(err => {
        console.error('Failed to copy:', err);
        alert('Failed to copy link to clipboard');
    });
}

// Close modal when clicking outside
document.getElementById('imageModal').addEventListener('click', function (e) {
    if (e.target === this) {
        closeImageModal();
    }
});

// Close modal on Escape key
document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape' && !document.getElementById('imageModal').classList.contains('hidden')) {
        closeImageModal();
    }
});