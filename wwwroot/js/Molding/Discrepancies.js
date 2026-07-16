

    // Accordion Toggle
    document.querySelectorAll('.disc-title').forEach(header => {
        header.addEventListener('click', function () {
            const targetId = this.getAttribute('data-target');
            const body = document.getElementById(targetId);
            const arrow = this.querySelector('.arrow-icon');
            const isOpen = body.classList.contains('open');

            document.querySelectorAll('.disc-body').forEach(x => x.classList.remove('open'));
            document.querySelectorAll('.arrow-icon').forEach(x => x.classList.remove('rotate'));
            document.querySelectorAll('.disc-title').forEach(x => x.classList.remove('active'));

            if (!isOpen) {
                body.classList.add('open');
                arrow.classList.add('rotate');
                this.classList.add('active');
            }
        });
    });

    // Click outside to close
    document.addEventListener('click', function (e) {
        if (!e.target.closest('.disc-item')) {
            document.querySelectorAll('.disc-body').forEach(x => x.classList.remove('open'));
            document.querySelectorAll('.arrow-icon').forEach(x => x.classList.remove('rotate'));
            document.querySelectorAll('.disc-title').forEach(x => x.classList.remove('active'));
        }
    });

    // Search
    document.getElementById('modelSearch').addEventListener('keyup', function () {
        const keyword = this.value.toLowerCase();
        document.querySelectorAll('.disc-item').forEach(card => {
            const modelName = card.querySelector('.model-name').innerText.toLowerCase();
            card.style.display = modelName.includes(keyword) ? '' : 'none';
        });
    });