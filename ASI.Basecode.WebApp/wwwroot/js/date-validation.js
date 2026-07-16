document.addEventListener('DOMContentLoaded', function() {
    const forms = document.querySelectorAll('form');
    
    forms.forEach(form => {
        const startDates = Array.from(form.querySelectorAll('input[type="date"]')).filter(input => 
            (input.id && input.id.toLowerCase().includes('start')) || 
            (input.name && input.name.toLowerCase().includes('start'))
        );
        
        const endDates = Array.from(form.querySelectorAll('input[type="date"]')).filter(input => 
            (input.id && input.id.toLowerCase().includes('end')) || 
            (input.name && input.name.toLowerCase().includes('end'))
        );
        
        if (startDates.length > 0 && endDates.length > 0) {
            for (let i = 0; i < Math.min(startDates.length, endDates.length); i++) {
                const startInput = startDates[i];
                const endInput = endDates[i];
                
                function updateConstraints() {
                    if (startInput.value) {
                        endInput.min = startInput.value;
                    } else {
                        endInput.removeAttribute('min');
                    }
                    
                    if (endInput.value) {
                        startInput.max = endInput.value;
                    } else {
                        startInput.removeAttribute('max');
                    }
                }
                
                startInput.addEventListener('change', updateConstraints);
                endInput.addEventListener('change', updateConstraints);
                
                updateConstraints();
                
                form.addEventListener('submit', function(e) {
                    if ((startInput.value && !endInput.value) || (!startInput.value && endInput.value)) {
                        e.preventDefault();
                        
                        if (!startInput.value) {
                            startInput.setCustomValidity('Please provide a start date.');
                            startInput.reportValidity();
                        } else {
                            endInput.setCustomValidity('Please provide an end date.');
                            endInput.reportValidity();
                        }
                    } else {
                        startInput.setCustomValidity('');
                        endInput.setCustomValidity('');
                        
                        if (startInput.value && endInput.value && startInput.value > endInput.value) {
                            e.preventDefault();
                            startInput.setCustomValidity('Start date cannot be after end date.');
                            startInput.reportValidity();
                        }
                    }
                });
                
                startInput.addEventListener('input', () => startInput.setCustomValidity(''));
                endInput.addEventListener('input', () => endInput.setCustomValidity(''));
            }
        }
    });
});
