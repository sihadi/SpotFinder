// Formatage automatique des numéros de téléphone
document.addEventListener('DOMContentLoaded', function () {
    // Format phone numbers
    const phoneInputs = document.querySelectorAll('input[type="tel"]');
    phoneInputs.forEach(input => {
        input.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length > 10) value = value.substr(0, 10);

            // Format: 0612345678 -> 06 12 34 56 78
            if (value.length > 2) {
                value = value.match(/.{1,2}/g).join(' ');
            }

            e.target.value = value;
        });
    });

    // Format card numbers
    const cardInputs = document.querySelectorAll('input[name="CarteBancaireNumero"]');
    cardInputs.forEach(input => {
        input.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length > 16) value = value.substr(0, 16);

            // Format: 1234567890123456 -> 1234 5678 9012 3456
            if (value.length > 4) {
                value = value.match(/.{1,4}/g).join(' ');
            }

            e.target.value = value;
        });
    });

    // Format expiration date
    const expirationInputs = document.querySelectorAll('input[name="CarteBancaireExpiration"]');
    expirationInputs.forEach(input => {
        input.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length > 4) value = value.substr(0, 4);

            // Format: 1225 -> 12/25
            if (value.length >= 2) {
                value = value.substr(0, 2) + '/' + value.substr(2);
            }

            e.target.value = value;
        });
    });

    // Format CVV
    const cvvInputs = document.querySelectorAll('input[name="CarteBancaireCVV"]');
    cvvInputs.forEach(input => {
        input.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');
            if (value.length > 3) value = value.substr(0, 3);
            e.target.value = value;
        });
    });

    // Auto-dismiss alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 300);
        }, 5000);
    });

    // Smooth scroll
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });

    // Print QR Code
    window.printQRCode = function () {
        window.print();
    };

    // Copy to clipboard
    window.copyToClipboard = function (text) {
        navigator.clipboard.writeText(text).then(() => {
            alert('Copié dans le presse-papiers!');
        });
    };
});

// Loading spinner
function showLoading() {
    const loader = document.createElement('div');
    loader.id = 'loading-spinner';
    loader.className = 'fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50';
    loader.innerHTML = `
        <div class="animate-spin rounded-full h-16 w-16 border-t-4 border-b-4 border-purple-500"></div>
    `;
    document.body.appendChild(loader);
}

function hideLoading() {
    const loader = document.getElementById('loading-spinner');
    if (loader) {
        loader.remove();
    }
}

// Toast notifications
function showToast(message, type = 'info') {
    const colors = {
        success: 'bg-green-500',
        error: 'bg-red-500',
        warning: 'bg-orange-500',
        info: 'bg-blue-500'
    };

    const toast = document.createElement('div');
    toast.className = `fixed bottom-4 right-4 ${colors[type]} text-white px-6 py-3 rounded-lg shadow-lg z-50 animate-slide-in`;
    toast.textContent = message;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.style.opacity = '0';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

console.log('SpotFinder loaded successfully! 🚗');