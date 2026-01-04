async function addToCart(productId) {
    const qtyInput = document.getElementById(`qty-${productId}`);
    const btn = document.querySelector(`#qty-${productId} ~ .ad-btn`);
    const msgBox = document.getElementById(`msg-${productId}`);

    const quantity = Math.max(1, parseInt(qtyInput?.value || 1));

    if (btn) btn.disabled = true;

    function showMessage(text, type = 'success') {
        if (!msgBox) return;
        msgBox.textContent = text;
        msgBox.className = `cart-msg show ${type}`;
        setTimeout(() => msgBox.classList.remove('show'), 2000);
    }

    try {
        const formData = new FormData();
        formData.append('productId', productId);
        formData.append('quantity', quantity);

        const res = await fetch('/Cart/Add', {
            method: 'POST',
            body: formData
        });

        if (res.ok) {
            showMessage('تمت إضافة المنتج إلى السلة', 'success');
            if (qtyInput) qtyInput.value = 1;
        } else if (res.status === 401) {
            showMessage('يجب تسجيل الدخول أولاً', 'warning');
        } else {
            showMessage('حدث خطأ', 'error');
        }
    } catch (error) {
        console.error(error);
        showMessage('تعذر التواصل مع الخادم', 'error');
    } finally {
        if (btn) btn.disabled = false;
    }
}